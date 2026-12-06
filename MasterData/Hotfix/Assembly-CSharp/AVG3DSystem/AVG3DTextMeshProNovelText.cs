using System.Runtime.CompilerServices;
using System.Text;
using LogEngine;
using TMPro;
using UnityEngine;

namespace AVG3DSystem;

public class AVG3DTextMeshProNovelText : MonoBehaviour
{
	private float LDFDKFBCNIF;

	private TMP_Text IGPJLKEBLGE;

	[CompilerGenerated]
	private KCJHFLNNKKN JOMAPHBHELH__BackingField;

	private bool FHMGBADPPCK;

	private AVG3DUguiTextFadeTMP IAKHIFGELJH;

	[CompilerGenerated]
	private bool KOIKAHAGIKF__BackingField;

	[CompilerGenerated]
	private bool LBADALJGCPG__BackingField;

	public TMP_Text HHKHMBHECCI => JGEJNDODHIP.MCJFCCOOKJM(this, ref IGPJLKEBLGE);

	public int FGCFICIFPEG
	{
		get
		{
			return HHKHMBHECCI.maxVisibleCharacters;
		}
		set
		{
			if (HHKHMBHECCI.maxVisibleCharacters != value)
			{
				HHKHMBHECCI.maxVisibleCharacters = value;
				BMCHFLADBEF();
			}
		}
	}

	public Color LFPLAOOIIHC
	{
		get
		{
			return HHKHMBHECCI.color;
		}
		set
		{
			HHKHMBHECCI.color = value;
		}
	}

	public Vector3 BFGPLOJFKFM
	{
		get
		{
			if (GMKKHHMPGLH)
			{
				JGHIKIBDKHL();
			}
			int num = HHKHMBHECCI.maxVisibleCharacters - 1;
			TMP_TextInfo textInfo = HHKHMBHECCI.textInfo;
			int num2 = textInfo.characterInfo.Length;
			if (num < 0 || num2 <= num)
			{
				Debug.LogFormat("index={0} len={1} ", num, num2);
				return HHKHMBHECCI.rectTransform.anchoredPosition3D;
			}
			TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[num];
			TMP_LineInfo tMP_LineInfo = textInfo.lineInfo[tMP_CharacterInfo.lineNumber];
			Vector3 bottomRight = tMP_CharacterInfo.bottomRight;
			bottomRight.y = tMP_LineInfo.baseline;
			return bottomRight;
		}
	}

	public KCJHFLNNKKN NHEIJLGMBFL
	{
		[CompilerGenerated]
		get
		{
			return JOMAPHBHELH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JOMAPHBHELH__BackingField = value;
		}
	}

	private bool GMKKHHMPGLH
	{
		[CompilerGenerated]
		get
		{
			return KOIKAHAGIKF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KOIKAHAGIKF__BackingField = value;
		}
	}

	private bool JENMMJFKBCO
	{
		[CompilerGenerated]
		get
		{
			return LBADALJGCPG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LBADALJGCPG__BackingField = value;
		}
	}

	public void NCLCMIPCIAI(string EFAOABPGIJN, float LDFDKFBCNIF = 0f)
	{
		HHKHMBHECCI.text = "";
		if ((bool)IAKHIFGELJH)
		{
			IAKHIFGELJH.enabled = false;
		}
		NHEIJLGMBFL = new KCJHFLNNKKN(EFAOABPGIJN);
		LDFDKFBCNIF = LDFDKFBCNIF;
		GMKKHHMPGLH = true;
	}

	public void NIJCKENBIHJ()
	{
		HLIEMNFBHIE(KCJHFLNNKKN.KCACOICILOO, 0);
	}

	public void FANBMNGPLKC()
	{
		if (IAKHIFGELJH == null)
		{
			IAKHIFGELJH = GetComponent<AVG3DUguiTextFadeTMP>();
		}
		IAKHIFGELJH.FANBMNGPLKC = true;
	}

	public void EKELMLFAEFL()
	{
		if (IAKHIFGELJH == null)
		{
			IAKHIFGELJH = GetComponent<AVG3DUguiTextFadeTMP>();
		}
		IAKHIFGELJH.FANBMNGPLKC = false;
	}

	private void Awake()
	{
		IAKHIFGELJH = GetComponent<AVG3DUguiTextFadeTMP>();
	}

	private void BMCHFLADBEF()
	{
	}

	private void PGOIDCKCNEM(bool FEPNJMNBFFD, bool OGPEDKAFAKL)
	{
		string text = KHFBFKHJEKN();
		if (IAKHIFGELJH != null)
		{
			HHKHMBHECCI.text = "";
			HHKHMBHECCI.ForceMeshUpdate(FEPNJMNBFFD);
			IAKHIFGELJH.enabled = true;
			IAKHIFGELJH.ACFNDJNNABB(text);
		}
		else
		{
			HHKHMBHECCI.text = text;
			HHKHMBHECCI.ForceMeshUpdate(FEPNJMNBFFD);
		}
	}

	public void JGHIKIBDKHL(bool FEPNJMNBFFD = false)
	{
		if (NHEIJLGMBFL == null || LDFDKFBCNIF > 0f)
		{
			LDFDKFBCNIF -= Time.deltaTime;
			return;
		}
		PGOIDCKCNEM(FEPNJMNBFFD, OGPEDKAFAKL: false);
		GMKKHHMPGLH = false;
	}

	private string KHFBFKHJEKN()
	{
		StringBuilder stringBuilder = new StringBuilder();
		KHFBFKHJEKN(stringBuilder);
		return stringBuilder.ToString();
	}

	public AVG3DTextMeshProNovelText()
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

	public void MEGBENKDIPG(string EFAOABPGIJN)
	{
		LDFDKFBCNIF = 0f;
		NHEIJLGMBFL = new KCJHFLNNKKN(EFAOABPGIJN);
		GMKKHHMPGLH = true;
	}

	internal bool PKBGCIMONOK(string EFAOABPGIJN, out int CCFNJIAIHMB, out string LPLOGECPCKA)
	{
		MEGBENKDIPG(EFAOABPGIJN);
		JGHIKIBDKHL(FEPNJMNBFFD: true);
		if (!HHKHMBHECCI.isTextOverflowing)
		{
			CCFNJIAIHMB = HHKHMBHECCI.textInfo.characterCount;
			LPLOGECPCKA = "";
			return true;
		}
		int firstOverflowCharacterIndex = HHKHMBHECCI.firstOverflowCharacterIndex;
		int length = EFAOABPGIJN.Length;
		CCFNJIAIHMB = length - firstOverflowCharacterIndex;
		if (length <= firstOverflowCharacterIndex || firstOverflowCharacterIndex + CCFNJIAIHMB - 1 > length)
		{
			LPLOGECPCKA = $"Index over overflowIndex={firstOverflowCharacterIndex} len={length} count ={CCFNJIAIHMB}";
			LoggerHelper.Error(LPLOGECPCKA);
		}
		else
		{
			LPLOGECPCKA = $"Index over overflowIndex={firstOverflowCharacterIndex} len={length} count ={CCFNJIAIHMB}";
			LPLOGECPCKA = LPLOGECPCKA + EFAOABPGIJN.Substring(0, firstOverflowCharacterIndex) + FIGCMCFOLMA.PKBJDDMKOOD(EFAOABPGIJN.Substring(firstOverflowCharacterIndex, CCFNJIAIHMB - 1), "color", "red");
		}
		return false;
	}

	public void AEEJFHGELBC(KCJHFLNNKKN NGCKICMLPFI, float LDFDKFBCNIF = 0f)
	{
		HHKHMBHECCI.text = "";
		if ((bool)IAKHIFGELJH)
		{
			IAKHIFGELJH.enabled = false;
		}
		NHEIJLGMBFL = NGCKICMLPFI;
		LDFDKFBCNIF = LDFDKFBCNIF;
		GMKKHHMPGLH = true;
	}

	private void Update()
	{
		if (GMKKHHMPGLH)
		{
			if (IAKHIFGELJH == null)
			{
				IAKHIFGELJH = GetComponent<AVG3DUguiTextFadeTMP>();
			}
			JGHIKIBDKHL();
		}
	}

	public void DDEJBFGDKLL()
	{
		LDFDKFBCNIF = 0f;
	}

	public void HLIEMNFBHIE(KCJHFLNNKKN NGCKICMLPFI, int JKGKBGCPPDN)
	{
		LDFDKFBCNIF = 0f;
		NHEIJLGMBFL = NGCKICMLPFI;
		GMKKHHMPGLH = true;
	}

	private void KHFBFKHJEKN(StringBuilder MMPPIFAFIOM)
	{
		MMPPIFAFIOM.Append(NHEIJLGMBFL.DPNNMBAJPLN);
	}
}
