using UnityEngine;

namespace GF.DarKov.Aoi;

[DisallowMultipleComponent]
public sealed class DarKovAoiRuntimeConfig : MonoBehaviour
{
	private static DarKovAoiRuntimeConfig HIBKCGELMJI;

	[Header("AOI 三圈距离")]
	[SerializeField]
	private float _fullRange = 20f;

	[SerializeField]
	private float _liteRange = 25f;

	[SerializeField]
	private float _dormantRange = 30f;

	[SerializeField]
	[Header("卸载配置")]
	private float _unloadDelaySeconds = 2f;

	[SerializeField]
	[Header("整帧限流步长(帧,1=不限流;由内向外递增)")]
	private int _liteTickStride = 4;

	[SerializeField]
	private int _dormantTickStride = 8;

	public const int DefaultLiteTickStride = 4;

	public const int DefaultDormantTickStride = 8;

	public static DarKovAoiRuntimeConfig IMEHFOJFKKB => HIBKCGELMJI;

	public float FBJLCNAPONH => _fullRange;

	public float EDNNONALEPI => _liteRange;

	public float CPHHKHNIKEB => _dormantRange;

	public float EMFEKCFLMPF => _unloadDelaySeconds;

	public int PMBIKCDOLAK => _liteTickStride;

	public int EFMONLIHFDG => _dormantTickStride;

	public void CANAJMOAMLK(MJFJBPIEGOF KNIJPHELBJF, float GMGLNNBMGPL)
	{
		if (KNIJPHELBJF != null)
		{
			_fullRange = KNIJPHELBJF.FBJLCNAPONH;
			_liteRange = KNIJPHELBJF.EDNNONALEPI;
			_dormantRange = KNIJPHELBJF.CPHHKHNIKEB;
			_unloadDelaySeconds = GMGLNNBMGPL;
			BDOIKGFFFLP();
		}
	}

	private void Awake()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA6*/;
	}

	private void OnEnable()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA6*/;
	}

	public void EAILBJDEDHG(float AFFDKMMEFON, float FEGFDJKMEAN, float BECAFCEKDMC, float GMGLNNBMGPL)
	{
		_fullRange = AFFDKMMEFON;
		_liteRange = FEGFDJKMEAN;
		_dormantRange = BECAFCEKDMC;
		_unloadDelaySeconds = GMGLNNBMGPL;
		BDOIKGFFFLP();
	}

	private void OnDestroy()
	{
		if (HIBKCGELMJI == this)
		{
			HIBKCGELMJI = null;
		}
	}

	public void KJJDCAEPAGF(MJFJBPIEGOF KNIJPHELBJF)
	{
		if (KNIJPHELBJF != null)
		{
			BDOIKGFFFLP();
			KNIJPHELBJF.FBJLCNAPONH = _fullRange;
			KNIJPHELBJF.EDNNONALEPI = _liteRange;
			KNIJPHELBJF.CPHHKHNIKEB = _dormantRange;
			KNIJPHELBJF.DFNGLKLCKGE = _dormantRange;
		}
	}

	public void BDOIKGFFFLP()
	{
		_fullRange = Mathf.Max(1f, _fullRange);
		_liteRange = Mathf.Max(_fullRange, _liteRange);
		_dormantRange = Mathf.Max(_liteRange, _dormantRange);
		_unloadDelaySeconds = Mathf.Max(0f, _unloadDelaySeconds);
		_liteTickStride = Mathf.Max(1, _liteTickStride);
		_dormantTickStride = Mathf.Max(_liteTickStride, _dormantTickStride);
	}

	public static DarKovAoiRuntimeConfig JIDMBPOKILI()
	{
		if (HIBKCGELMJI != null)
		{
			return HIBKCGELMJI;
		}
		HIBKCGELMJI = Object.FindObjectOfType<DarKovAoiRuntimeConfig>();
		return HIBKCGELMJI;
	}
}
