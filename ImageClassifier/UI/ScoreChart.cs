using System.ComponentModel;
using System.Drawing.Drawing2D;
using ImageClassifier.Models;

namespace ImageClassifier.UI;

/// <summary>
/// Tüm kategorilerin güven skorlarını yatay çubuklarla gösteren özel kontrol.
/// En yüksek skorlu kategori yeşil, diğerleri mavi çizilir.
/// </summary>
public sealed class ScoreChart : Control
{
    private static readonly Color TopColor = Color.FromArgb(46, 160, 67);
    private static readonly Color OtherColor = Color.FromArgb(88, 140, 214);
    private static readonly Color TrackColor = Color.FromArgb(232, 236, 241);

    private IReadOnlyList<CategoryScore> _scores = Array.Empty<CategoryScore>();
    private string _emptyText = "Henüz tahmin yapılmadı.";

    public ScoreChart()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.UserPaint |
            ControlStyles.ResizeRedraw,
            true);
        BackColor = Color.White;
    }

    /// <summary>Gösterilecek skorlar (büyükten küçüğe sıralı verilmelidir).</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<CategoryScore> Scores
    {
        get => _scores;
        set
        {
            _scores = value ?? Array.Empty<CategoryScore>();
            Invalidate();
        }
    }

    /// <summary>Skor yokken gösterilen yazı.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string EmptyText
    {
        get => _emptyText;
        set
        {
            _emptyText = value ?? string.Empty;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        if (_scores.Count == 0)
        {
            TextRenderer.DrawText(g, _emptyText, Font, ClientRectangle, Color.Gray,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            return;
        }

        const int labelWidth = 130;
        const int percentWidth = 72;
        const int padding = 8;

        int rowHeight = Math.Min(44, (Height - padding) / _scores.Count);
        int barLeft = padding + labelWidth;
        int barWidth = Math.Max(10, Width - barLeft - percentWidth - padding);
        int barHeight = Math.Max(8, rowHeight - 16);

        using var boldFont = new Font(Font, FontStyle.Bold);
        using var trackBrush = new SolidBrush(TrackColor);

        for (int i = 0; i < _scores.Count; i++)
        {
            CategoryScore score = _scores[i];
            bool isTop = i == 0;
            int top = padding + i * rowHeight;
            Font rowFont = isTop ? boldFont : Font;

            var labelRect = new Rectangle(padding, top, labelWidth - 6, rowHeight);
            TextRenderer.DrawText(g, score.Label, rowFont, labelRect, ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            var track = new Rectangle(barLeft, top + (rowHeight - barHeight) / 2, barWidth, barHeight);
            g.FillRectangle(trackBrush, track);

            float probability = Math.Clamp(score.Probability, 0f, 1f);
            int filled = (int)Math.Round(barWidth * probability);
            if (filled > 0)
            {
                using var barBrush = new SolidBrush(isTop ? TopColor : OtherColor);
                g.FillRectangle(barBrush, track.X, track.Y, filled, track.Height);
            }

            var percentRect = new Rectangle(track.Right + 4, top, percentWidth - 4, rowHeight);
            TextRenderer.DrawText(g, score.PercentText, rowFont, percentRect, ForeColor,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
        }
    }
}
