using UnityEngine;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LFrameAnimImage", 11)]
public class LFrameAnimImage : LRawImage
{
	private Color transparentColor = new Color(255f, 255f, 255f, 0f);

	private Color showColor = new Color(255f, 255f, 255f, 1f);

	[SerializeField]
	[Tooltip("每排有多少帧图")]
	[Range(1f, 16f)]
	private int m_frameCountPerRow = 1;

	[SerializeField]
	[Tooltip("每列有多少帧图")]
	[Range(1f, 16f)]
	private int m_frameCountPerCol = 1;

	[SerializeField]
	[Tooltip("总共有多少帧图")]
	private int m_frameCount = 1;

	[SerializeField]
	[Tooltip("帧动画的播放帧率")]
	[Range(0f, 120f)]
	private float m_frameAnimFps = 8f;

	[SerializeField]
	[Tooltip("帧动画参数设置完毕")]
	private bool m_frameAnimParamsComplete;

	[SerializeField]
	[Tooltip("选择帧动画的第几帧")]
	private int m_frameSelectCount;

	private float m_frameAnimTime;

	private int m_frameIndex;

	[SerializeField]
	[Tooltip("边缘缩进")]
	[Range(0f, 1f)]
	private float m_bleedingRatio = 0.01f;

	private float bleedingWidth = 0.01f;

	private float bleedingHeight = 0.01f;

	public int frameCountPerRow
	{
		get
		{
			return m_frameCountPerRow;
		}
		set
		{
			m_frameCountPerRow = value;
			SetFrameIndex(0);
			if (!m_frameAnimParamsComplete)
			{
				color = transparentColor;
			}
		}
	}

	public int frameCountPerCol
	{
		get
		{
			return m_frameCountPerCol;
		}
		set
		{
			m_frameCountPerCol = value;
		}
	}

	public int frameCount
	{
		get
		{
			return m_frameCount;
		}
		set
		{
			m_frameCount = value;
		}
	}

	public float frameAnimFps
	{
		get
		{
			if (Mathf.Approximately(m_frameAnimFps, 0f))
			{
				m_frameAnimFps = 8f;
			}
			return m_frameAnimFps;
		}
		set
		{
			m_frameAnimFps = value;
		}
	}

	public bool frameAnimParamsComplete
	{
		get
		{
			return m_frameAnimParamsComplete;
		}
		set
		{
			m_frameAnimParamsComplete = value;
			if (m_frameAnimParamsComplete)
			{
				m_frameAnimTime = 0f;
				SetFrameIndex(0);
				color = showColor;
			}
			else
			{
				color = transparentColor;
				SetFrameIndex(m_frameSelectCount);
			}
		}
	}

	public int frameSelectCount
	{
		get
		{
			return m_frameSelectCount;
		}
		set
		{
			m_frameSelectCount = value;
		}
	}

	public int curFrameIndex => m_frameIndex;

	public float bleedingRatio
	{
		get
		{
			return m_bleedingRatio;
		}
		set
		{
			m_bleedingRatio = value;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		m_frameAnimTime = 0f;
		if (m_frameSelectCount != 0)
		{
			SetFrameIndex(m_frameSelectCount);
		}
		color = (m_frameAnimParamsComplete ? showColor : transparentColor);
	}

	private void Update()
	{
		if (frameAnimParamsComplete)
		{
			UpdateFrameIndex(Time.deltaTime);
		}
	}

	public override void LoadTexture(string texturePath)
	{
		m_frameAnimTime = 0f;
		base.LoadTexture(texturePath);
		if (texture != null)
		{
			frameAnimParamsComplete = true;
		}
	}

	private void UpdateFrameIndex(float dt)
	{
		if ((bool)texture && m_frameCountPerRow != 0 && m_frameCountPerCol != 0 && frameCount != 0)
		{
			int num = Mathf.FloorToInt(m_frameAnimTime * m_frameAnimFps) % frameCount;
			if (frameCount != 1 && (num != m_frameIndex || !Mathf.Approximately(uvRect.width, 1f / (float)m_frameCountPerRow - bleedingWidth * 2f)))
			{
				SetFrameIndex(num);
			}
			m_frameAnimTime += dt;
		}
	}

	public void SetFrameIndex(int index)
	{
		if ((bool)texture && m_frameCountPerRow != 0 && m_frameCountPerCol != 0 && frameCount != 0)
		{
			m_frameIndex = index;
			float num = (float)(index % m_frameCountPerRow) / (float)m_frameCountPerRow;
			float num2 = (float)(m_frameCountPerCol - 1 - index / m_frameCountPerRow) / (float)m_frameCountPerCol;
			float num3 = 1f / (float)m_frameCountPerRow;
			float num4 = 1f / (float)m_frameCountPerCol;
			bleedingWidth = num3 * bleedingRatio;
			bleedingHeight = num4 * bleedingRatio;
			uvRect = new Rect(num + bleedingWidth, num2 + bleedingHeight, 1f / (float)m_frameCountPerRow - bleedingWidth * 2f, 1f / (float)m_frameCountPerCol - bleedingHeight * 2f);
		}
	}
}
