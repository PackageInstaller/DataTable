using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utage;

namespace CustomLive2d;

public class CustomLive2dGraphicObject : MonoBehaviour, IAdvGraphicObjectCustom, IAdvGraphicObjectCustomCommand
{
	[CompilerGenerated]
	private sealed class LMEDLDGOFIO
	{
		public CustomLive2dGraphicObject _003C_003E4__this;

		public PADIGMNNLBN currentData;

		public Action onComplete;

		internal void GJNIOCDCEKK(Timer x)
		{
			if (_003C_003E4__this.OAFOPMHHOPH == null)
			{
				return;
			}
			for (int num = _003C_003E4__this.OAFOPMHHOPH.Count - 1; num >= 0; num--)
			{
				PADIGMNNLBN pADIGMNNLBN = _003C_003E4__this.OAFOPMHHOPH.get_Item(num);
				if (x.Time >= pADIGMNNLBN.FJGEBJEBPJG)
				{
					if (currentData != pADIGMNNLBN)
					{
						_003C_003E4__this.GINLOPPCLKJ(pADIGMNNLBN);
						currentData = pADIGMNNLBN;
					}
					break;
				}
			}
		}

		internal void MNICGMEBFEE(Timer x)
		{
			_003C_003E4__this.GINLOPPCLKJ(_003C_003E4__this.CMKPPMPCEFM);
			if (onComplete != null)
			{
				onComplete();
			}
		}

		public LMEDLDGOFIO()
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

	[CompilerGenerated]
	private sealed class JMLKJHIJJKA
	{
		public CustomLive2dGraphicObject _003C_003E4__this;

		public PADIGMNNLBN data;

		public JMLKJHIJJKA()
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

		internal bool BAEKOGOLGNG(AdvCharacterSettingData item)
		{
			if (item == null)
			{
				return false;
			}
			if (item.Name.Equals(_003C_003E4__this.CIILIOELAJP.ParentObject.gameObject.name))
			{
				return item.Pattern.Equals(data.LOPIOJPHBAN);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class JMKEHPNJGBN
	{
		public string animationStateName;

		public JMKEHPNJGBN()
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

		internal bool OJFFLKJCLFA(CustomLive2dMotionData d)
		{
			if (d != null)
			{
				return d.name == animationStateName;
			}
			return false;
		}
	}

	private static float NNHPGBPCPAK = 1.5f;

	[SerializeField]
	private AdvEngine engine;

	public static readonly char PatterSplitChar = '|';

	private float LDCOLOONIAE;

	private AdvGraphicObjectCustom LDODMDHFCBI;

	private CustomLive2dRenderController GHGIMDEOPOP;

	private CustomLive2dLipSynch NPJFIGNLNAC;

	private CustomLive2dAutoEyeBlinkInput AHELLPBCCFC;

	private CustomLive2dExpressionController OPDPOLIOLJG;

	private CustomLive2dEyesBlinkController IEDIDFPJPDE;

	private CustomLive2dMotionController JDMPILHFAHF;

	private CustomLive2dMotions CMKBCNNHEBA;

	private Timer IGGJIGCDGHA;

	private AdvCharacterSettingData MHBGAAPILOH;

	private List<PADIGMNNLBN> OAFOPMHHOPH;

	private PADIGMNNLBN CMKPPMPCEFM;

	public AdvEngine AFCNKFAELJK => engine ?? (engine = UnityEngine.Object.FindObjectOfType<AdvEngine>());

	private AdvGraphicObjectCustom CIILIOELAJP
	{
		get
		{
			if (LDODMDHFCBI == null)
			{
				LDODMDHFCBI = GetComponentInParent<AdvGraphicObjectCustom>();
			}
			return LDODMDHFCBI;
		}
	}

	private CustomLive2dRenderController EAOHNENIOOA => LHNGKALMHLN.MCJFCCOOKJM(this, ref GHGIMDEOPOP);

	public CustomLive2dLipSynch HBACIJEGGBH => LHNGKALMHLN.MCJFCCOOKJM(this, ref NPJFIGNLNAC);

	public CustomLive2dAutoEyeBlinkInput NHCJMFKBDFC => LHNGKALMHLN.MCJFCCOOKJM(this, ref AHELLPBCCFC);

	public CustomLive2dExpressionController ENEIEHCGOAD => LHNGKALMHLN.MCJFCCOOKJM(this, ref OPDPOLIOLJG);

	public CustomLive2dEyesBlinkController OBEBEBKBKEE => LHNGKALMHLN.MCJFCCOOKJM(this, ref IEDIDFPJPDE);

	public CustomLive2dMotionController MHCKEDHEMDL
	{
		get
		{
			if (JDMPILHFAHF == null)
			{
				JDMPILHFAHF = LHNGKALMHLN.MCJFCCOOKJM(this, ref JDMPILHFAHF);
			}
			return JDMPILHFAHF;
		}
	}

	public CustomLive2dMotions NEGBJPMPFAM
	{
		get
		{
			if (CMKBCNNHEBA == null)
			{
				CMKBCNNHEBA = LHNGKALMHLN.MCJFCCOOKJM(this, ref CMKBCNNHEBA);
			}
			return CMKBCNNHEBA;
		}
	}

	public Timer FPBLDEELLAG
	{
		get
		{
			if (IGGJIGCDGHA == null)
			{
				IGGJIGCDGHA = gameObject.AddComponent<Timer>();
			}
			return IGGJIGCDGHA;
		}
		private set
		{
			IGGJIGCDGHA = value;
		}
	}

	public AdvCharacterSettingData LFDOFOGMHIP
	{
		get
		{
			if (MHBGAAPILOH == null)
			{
				MHBGAAPILOH = AFCNKFAELJK.DataManager.SettingDataManager.CharacterSetting.List.FirstOrDefault((AdvCharacterSettingData OIAPNLFMIFI) => OIAPNLFMIFI.Name.Equals(CIILIOELAJP.ParentObject.gameObject.name));
			}
			return MHBGAAPILOH;
		}
	}

	private void Start()
	{
		if (!(HBACIJEGGBH != null) || !(AFCNKFAELJK != null))
		{
			return;
		}
		AdvGraphicObjectCustom componentInParent = GetComponentInParent<AdvGraphicObjectCustom>();
		if (!(componentInParent != null))
		{
			return;
		}
		LDCOLOONIAE = 0f;
		HBACIJEGGBH.CharacterLabel = componentInParent.ParentObject.gameObject.name;
		HBACIJEGGBH.OnCheckTextLipSync.AddListener((LipSynchBase x) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0004: Stack underflow*/>> /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xEB*/;
		});
		OBEBEBKBKEE.enabled = false;
	}

	public CustomLive2dGraphicObject()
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

	protected void LHFCEJPJGKG(AdvEyeBlinkData DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null)
		{
			_ = OBEBEBKBKEE != null;
			NHCJMFKBDFC.Mean = DMLAAAJAFLL.IntervalMin;
			NHCJMFKBDFC.MaximumDeviation = DMLAAAJAFLL.IntervalMax;
			NHCJMFKBDFC.Timescale = DMLAAAJAFLL.RandomDoubleEyeBlink;
		}
		else if (OBEBEBKBKEE != null)
		{
			OBEBEBKBKEE.enabled = false;
		}
	}

	public void ChangeResourceOnDrawSub(AdvGraphicInfo GMJCMGJNLKM)
	{
		EAOHNENIOOA.GGGMNGFNPJH = CIILIOELAJP.Layer.SettingData.Order;
		ABALCBJEFAB(GMJCMGJNLKM.LipSynchData);
		LHFCEJPJGKG(GMJCMGJNLKM.EyeBlinkData);
	}

	public void OnEffectColorsChange(AdvEffectColor DEMILDDLMBN)
	{
		EAOHNENIOOA.Opacity = DEMILDDLMBN.MulColor.a;
	}

	[CompilerGenerated]
	private bool KHIFDJMAOIC(AdvCharacterSettingData OIAPNLFMIFI)
	{
		return OIAPNLFMIFI.Name.Equals(CIILIOELAJP.ParentObject.gameObject.name);
	}

	protected void ABALCBJEFAB(AdvLipSynchData DMLAAAJAFLL)
	{
		if (HBACIJEGGBH == null)
		{
			return;
		}
		if (DMLAAAJAFLL == null)
		{
			if (HBACIJEGGBH.IsPlaying)
			{
				HBACIJEGGBH.Cancel();
			}
			return;
		}
		HBACIJEGGBH.PFMGBJIDGNE.Gain = DMLAAAJAFLL.ScaleVoiceVolume;
		if (HBACIJEGGBH.Type == DMLAAAJAFLL.Type)
		{
			if (!HBACIJEGGBH.IsPlaying)
			{
				HBACIJEGGBH.Play();
			}
		}
		else
		{
			HBACIJEGGBH.Type = DMLAAAJAFLL.Type;
			HBACIJEGGBH.Play();
		}
	}

	public void GGDJNBLADFD(string MADAODNDODI)
	{
		JMKEHPNJGBN CS_0024_003C_003E8__locals2 = new JMKEHPNJGBN();
		CS_0024_003C_003E8__locals2.animationStateName = MADAODNDODI;
		if (NEGBJPMPFAM != null && NEGBJPMPFAM.motionDataList != null && NEGBJPMPFAM.motionDataList.ListMotion != null)
		{
			CustomLive2dMotionData customLive2dMotionData = NEGBJPMPFAM.motionDataList.ListMotion.FirstOrDefault((CustomLive2dMotionData d) => d != null && d.name == CS_0024_003C_003E8__locals2.animationStateName);
			if (customLive2dMotionData != null && MHCKEDHEMDL != null)
			{
				MHCKEDHEMDL.AOGJLPCPFGJ();
				MHCKEDHEMDL.GGDJNBLADFD(customLive2dMotionData, 0, 3, ABIFNFEAIOP: false);
			}
		}
	}

	public void AJNFKNHOLIE(float LDFDKFBCNIF, Action NBMEINEPCOJ)
	{
		LMEDLDGOFIO CS_0024_003C_003E8__locals14 = new LMEDLDGOFIO();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.onComplete = NBMEINEPCOJ;
		CS_0024_003C_003E8__locals14.currentData = null;
		if (OAFOPMHHOPH != null && OAFOPMHHOPH.Count > 0 && OAFOPMHHOPH.get_Item(0).FJGEBJEBPJG == 0f)
		{
			GINLOPPCLKJ(OAFOPMHHOPH.get_Item(0));
			CS_0024_003C_003E8__locals14.currentData = OAFOPMHHOPH.get_Item(0);
		}
		FPBLDEELLAG.StartTimer(AFCNKFAELJK.Page.ToSkippedTime(CMKPPMPCEFM.FJGEBJEBPJG), FPBLDEELLAG.Unscaled, (Timer x) =>
		{
		}, (Timer x) =>
		{
			if (CS_0024_003C_003E8__locals14._003C_003E4__this.OAFOPMHHOPH != null)
			{
				for (int num = CS_0024_003C_003E8__locals14._003C_003E4__this.OAFOPMHHOPH.Count - 1; num >= 0; num--)
				{
					PADIGMNNLBN pADIGMNNLBN = CS_0024_003C_003E8__locals14._003C_003E4__this.OAFOPMHHOPH.get_Item(num);
					if (x.Time >= pADIGMNNLBN.FJGEBJEBPJG)
					{
						if (CS_0024_003C_003E8__locals14.currentData != pADIGMNNLBN)
						{
							CS_0024_003C_003E8__locals14._003C_003E4__this.GINLOPPCLKJ(pADIGMNNLBN);
							CS_0024_003C_003E8__locals14.currentData = pADIGMNNLBN;
						}
						break;
					}
				}
			}
		}, (Timer x) =>
		{
			CS_0024_003C_003E8__locals14._003C_003E4__this.GINLOPPCLKJ(CS_0024_003C_003E8__locals14._003C_003E4__this.CMKPPMPCEFM);
			if (CS_0024_003C_003E8__locals14.onComplete != null)
			{
				CS_0024_003C_003E8__locals14.onComplete();
			}
		}, LDFDKFBCNIF);
	}

	private void Update()
	{
		LDCOLOONIAE += engine.Time.DeltaTime;
		if (LDCOLOONIAE >= NNHPGBPCPAK && !OBEBEBKBKEE.enabled)
		{
			OBEBEBKBKEE.enabled = true;
		}
	}

	private void GINLOPPCLKJ(PADIGMNNLBN DMLAAAJAFLL)
	{
		JMLKJHIJJKA CS_0024_003C_003E8__locals7 = new JMLKJHIJJKA();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.data = DMLAAAJAFLL;
		int num = 0;
		AdvGraphicInfo advGraphicInfo;
		if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals7.data.LOPIOJPHBAN))
		{
			num = AFCNKFAELJK.DataManager.SettingDataManager.CharacterSetting.List.FindIndex((AdvCharacterSettingData item) =>
			{
				if (item == null)
				{
					return false;
				}
				return item.Name.Equals(CS_0024_003C_003E8__locals7._003C_003E4__this.CIILIOELAJP.ParentObject.gameObject.name) && item.Pattern.Equals(CS_0024_003C_003E8__locals7.data.LOPIOJPHBAN);
			}) - AFCNKFAELJK.DataManager.SettingDataManager.CharacterSetting.List.IndexOf(LFDOFOGMHIP);
			AdvGraphicInfoList advGraphicInfoList = AFCNKFAELJK.DataManager.SettingDataManager.CharacterSetting.KeyToGraphicInfo(AdvCharacterSetting.ToDataKey(CIILIOELAJP.ParentObject.gameObject.name, CS_0024_003C_003E8__locals7.data.LOPIOJPHBAN));
			advGraphicInfo = ((advGraphicInfoList == null) ? LFDOFOGMHIP.Graphic.Main : advGraphicInfoList.Main);
		}
		else
		{
			advGraphicInfo = LFDOFOGMHIP.Graphic.Main;
		}
		Debug.Log("SetExpressionIndex " + num);
		ENEIEHCGOAD.enabled = true;
		ENEIEHCGOAD.CurrentExpressionIndex = num;
		_ = CS_0024_003C_003E8__locals7.data.FJGEBJEBPJG;
		_ = 0f;
		HBACIJEGGBH.MFJOBGPEMCP();
		ABALCBJEFAB(advGraphicInfo.LipSynchData);
		LHFCEJPJGKG(advGraphicInfo.EyeBlinkData);
	}

	public void SetCommandArg(AdvCommand IPGDKGJKDNO, Action NBMEINEPCOJ)
	{
		string text = AdvCharacterInfo.ParsePatternOnly(IPGDKGJKDNO);
		float lDFDKFBCNIF = IPGDKGJKDNO.ParseCellOptional(AdvColumnName.Arg7, 0f);
		if (OAFOPMHHOPH != null)
		{
			OAFOPMHHOPH.Clear();
		}
		if (text.Contains(PatterSplitChar))
		{
			string[] array = text.Split(PatterSplitChar);
			OAFOPMHHOPH = new List<PADIGMNNLBN>(array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				if (string.IsNullOrEmpty(array[i]))
				{
					if (i == array.Length - 1)
					{
						CMKPPMPCEFM = OAFOPMHHOPH.OEAKDHDOBMI();
					}
					continue;
				}
				string[] array2 = array[i].Split(',');
				if (i != array.Length - 1)
				{
					if (array2.Length > 1)
					{
						OAFOPMHHOPH.Add(new PADIGMNNLBN(array2[0], float.Parse(array2[1])));
					}
					else
					{
						OAFOPMHHOPH.Add(new PADIGMNNLBN(array2[0], 0f));
					}
				}
				else if (array2.Length > 1)
				{
					CMKPPMPCEFM = new PADIGMNNLBN(array2[0], float.Parse(array2[1]));
				}
				else
				{
					CMKPPMPCEFM = new PADIGMNNLBN(text, 0.01f);
				}
			}
			AJNFKNHOLIE(lDFDKFBCNIF, NBMEINEPCOJ);
		}
		else
		{
			if (text.Contains(','))
			{
				string[] array3 = text.Split(',');
				CMKPPMPCEFM = new PADIGMNNLBN(array3[0], float.Parse(array3[1]));
			}
			else
			{
				CMKPPMPCEFM = new PADIGMNNLBN(text, 0.01f);
			}
			AJNFKNHOLIE(lDFDKFBCNIF, NBMEINEPCOJ);
		}
	}
}
