using System.Diagnostics;
using CommonFrameWork;
using TMPro;
using UnityEngine;

public class DzDebugLabelBar : MonoBehaviour
{
	public abstract class OOGBGMADLFJ
	{
		public abstract string MMPOONHEJOP();

		public virtual float JPFCAKCGEDP()
		{
			return 25f;
		}

		public virtual bool NFPCBJLKFBL()
		{
			return true;
		}

		protected OOGBGMADLFJ()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private static DzDebugLabelBar HHBEHFHEGNC;

	[SerializeField]
	private TextMeshProUGUI _textMeshPro;

	[SerializeField]
	private const float timeInterval = 2f;

	private float MIINNBDLIEC;

	private OOGBGMADLFJ EEEDLMDHJPI;

	public static DzDebugLabelBar NEHNHKGKEHF => HHBEHFHEGNC;

	public DzDebugLabelBar()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void GMLFPKKJKEB(bool JLDANEKNAAH)
	{
		if ((bool)_textMeshPro && _textMeshPro.gameObject.activeSelf != JLDANEKNAAH)
		{
			_textMeshPro.gameObject.SetActive(JLDANEKNAAH);
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private static void JMNEMOBDLJN(GameObject IIHMKDNGOAA)
	{
		if (!(null == IIHMKDNGOAA))
		{
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(Singleton<JIHMNDGPNMF>.Instance.CFFEEGGPKPJ("DebugUIBar.prefab"));
			if (!(null == gameObject))
			{
				gameObject.transform.parent = IIHMKDNGOAA.gameObject.transform;
				gameObject.transform.localScale = Vector3.one;
				gameObject.transform.localPosition = Vector3.zero;
			}
		}
	}

	public void Awake()
	{
		HHBEHFHEGNC = this;
		GMLFPKKJKEB(JLDANEKNAAH: false);
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void FNDFDGOGJGH(OOGBGMADLFJ CBJNHMPKKCN)
	{
		_ = null == NEHNHKGKEHF;
		if (!(null == NEHNHKGKEHF))
		{
			NEHNHKGKEHF.EEEDLMDHJPI = CBJNHMPKKCN;
			if (CBJNHMPKKCN != null && (bool)NEHNHKGKEHF._textMeshPro)
			{
				NEHNHKGKEHF._textMeshPro.fontSize = CBJNHMPKKCN.JPFCAKCGEDP();
			}
			bool flag = CBJNHMPKKCN?.NFPCBJLKFBL() ?? false;
			NEHNHKGKEHF.GMLFPKKJKEB(flag);
			NEHNHKGKEHF.MIINNBDLIEC = 2f;
			if (flag)
			{
				NEHNHKGKEHF.NCAEMOAMHEO();
			}
		}
	}

	private void NCAEMOAMHEO()
	{
		if ((bool)_textMeshPro && EEEDLMDHJPI != null)
		{
			_textMeshPro.text = EEEDLMDHJPI.MMPOONHEJOP();
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	private void LateUpdate()
	{
		if (EEEDLMDHJPI != null)
		{
			MIINNBDLIEC -= Time.deltaTime;
			bool flag = EEEDLMDHJPI.NFPCBJLKFBL();
			GMLFPKKJKEB(flag);
			if (flag && MIINNBDLIEC < 0f)
			{
				MIINNBDLIEC = 2f;
				NCAEMOAMHEO();
			}
		}
	}
}
