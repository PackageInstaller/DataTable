using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using GF.DarKov.AVG;
using UnityEngine;
using UnityEngine.UI;

public sealed class DAEMFKDMBDP
{
	private sealed class IMEOMPEOGIK
	{
		private readonly string HKALECDKCIC;

		private readonly Dictionary<string, string> BNJFKAMFOMH;

		private int GBFDGLCHEBG;

		public IMEOMPEOGIK(string EFAOABPGIJN, Dictionary<string, string> FABFKGGONJL)
		{
			HKALECDKCIC = EFAOABPGIJN ?? string.Empty;
			BNJFKAMFOMH = FABFKGGONJL;
		}

		public double MCJIKJFDIIN()
		{
			double result = AEBEIGNJJIK();
			EFCHCFKNLFA();
			if (GBFDGLCHEBG != HKALECDKCIC.Length)
			{
				throw new FormatException();
			}
			return result;
		}

		private double CEJEFDKPDLP()
		{
			EFCHCFKNLFA();
			if (FNMBBNMDKDM('+'))
			{
				return CEJEFDKPDLP();
			}
			if (FNMBBNMDKDM('-'))
			{
				return 0.0 - CEJEFDKPDLP();
			}
			if (FNMBBNMDKDM('('))
			{
				double result = AEBEIGNJJIK();
				if (!FNMBBNMDKDM(')'))
				{
					throw new FormatException();
				}
				return result;
			}
			if (GBFDGLCHEBG < HKALECDKCIC.Length && (char.IsLetter(HKALECDKCIC.get_Chars(GBFDGLCHEBG)) || HKALECDKCIC.get_Chars(GBFDGLCHEBG) == '_'))
			{
				int num = GBFDGLCHEBG++;
				while (GBFDGLCHEBG < HKALECDKCIC.Length && (char.IsLetterOrDigit(HKALECDKCIC.get_Chars(GBFDGLCHEBG)) || HKALECDKCIC.get_Chars(GBFDGLCHEBG) == '_'))
				{
					GBFDGLCHEBG++;
				}
				string key = HKALECDKCIC.Substring(num, GBFDGLCHEBG - num);
				if (!BNJFKAMFOMH.TryGetValue(key, out var value) || !double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					throw new FormatException();
				}
				return result2;
			}
			int gBFDGLCHEBG = GBFDGLCHEBG;
			while (GBFDGLCHEBG < HKALECDKCIC.Length && (char.IsDigit(HKALECDKCIC.get_Chars(GBFDGLCHEBG)) || HKALECDKCIC.get_Chars(GBFDGLCHEBG) == '.' || HKALECDKCIC.get_Chars(GBFDGLCHEBG) == 'e' || HKALECDKCIC.get_Chars(GBFDGLCHEBG) == 'E'))
			{
				GBFDGLCHEBG++;
			}
			if (gBFDGLCHEBG == GBFDGLCHEBG || !double.TryParse(HKALECDKCIC.Substring(gBFDGLCHEBG, GBFDGLCHEBG - gBFDGLCHEBG), NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
			{
				throw new FormatException();
			}
			return result3;
		}

		private bool FNMBBNMDKDM(char IMBDBDFDNLH)
		{
			EFCHCFKNLFA();
			if (GBFDGLCHEBG >= HKALECDKCIC.Length || HKALECDKCIC.get_Chars(GBFDGLCHEBG) != IMBDBDFDNLH)
			{
				return false;
			}
			GBFDGLCHEBG++;
			return true;
		}

		private double AGNAIJKLPFN()
		{
			double num = CEJEFDKPDLP();
			while (true)
			{
				EFCHCFKNLFA();
				if (FNMBBNMDKDM('*'))
				{
					num *= CEJEFDKPDLP();
					continue;
				}
				if (!FNMBBNMDKDM('/'))
				{
					break;
				}
				num /= CEJEFDKPDLP();
			}
			return num;
		}

		private void EFCHCFKNLFA()
		{
			while (GBFDGLCHEBG < HKALECDKCIC.Length && char.IsWhiteSpace(HKALECDKCIC.get_Chars(GBFDGLCHEBG)))
			{
				GBFDGLCHEBG++;
			}
		}

		private double AEBEIGNJJIK()
		{
			double num = AGNAIJKLPFN();
			while (true)
			{
				EFCHCFKNLFA();
				if (FNMBBNMDKDM('+'))
				{
					num += AGNAIJKLPFN();
					continue;
				}
				if (!FNMBBNMDKDM('-'))
				{
					break;
				}
				num -= AGNAIJKLPFN();
			}
			return num;
		}
	}

	private readonly struct KOMJGMFFEKJ(string LOFOELMBDBM, Vector2 OPADFCOKLIM, int CJNEODFGAGP)
	{
		public readonly string MOLMKCBPIAH = LOFOELMBDBM;

		public readonly Vector2 BMPKMJAHGJB = OPADFCOKLIM;

		public readonly int NHPBMHOLNIJ = CJNEODFGAGP;
	}

	[CompilerGenerated]
	private sealed class IKAPNAHFOME
	{
		public string commandId;

		internal bool DBCHIJFJHBJ(string id)
		{
			return string.Equals(id, commandId, StringComparison.OrdinalIgnoreCase);
		}

		public IKAPNAHFOME()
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
	private sealed class PACOCOGMEAN
	{
		public string property;

		public Func<Graphic, bool> _003C_003E9__1;

		internal bool HLIFBOPDIKM(GameObject target)
		{
			return DarKovAVGShaderTween.MBDFKOOLMEK(target).Any((Graphic graphic) => graphic.material != null && graphic.material.HasProperty(property));
		}

		public PACOCOGMEAN()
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

		internal bool BNCHGNMNPPE(Graphic graphic)
		{
			if (graphic.material != null)
			{
				return graphic.material.HasProperty(property);
			}
			return false;
		}
	}

	private static readonly string[] DCMPEMHIDMP = new string[45]
	{
		"Character", "CharacterOff", "CharacterExpression", "Bg", "BgOff", "Sprite", "SpriteOff", "Particle", "ParticleOff", "AddEffect",
		"SetItemAlpha", "SetItemBlur", "GlobalFade", "ZoomCamera", "Bgm", "Se", "Ambient", "StopBgm", "StopSe", "StopAmbient",
		"Video", "PlotOver", "Wait", "DisableClick", "SetUIFormat", "Communication", "ChangeMessageWindow", "GuiActive", "GuiFadeOut", "ChangeLayer",
		"CustomCharacter", "LipSync", "LipSyncOff", "Param", "PlayCharAnim", "RuleFadeIn", "RuleFadeOut", "SetShader", "SetShaderColor", "SetShaderFloat",
		"SetTrigger", "Shake", "Tween", "TweenOff", "ChangeSoundVolume"
	};

	private readonly DarKovAVGDebugOverlay HCMDFLKEFBN;

	private readonly DarKovAVGPresentation EOOMNCKCGFA;

	private readonly LIDFFAJJMIN GKOLDPGENGJ;

	private readonly Dictionary<string, string> FCBPBFMBPGL = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private bool EBOOCMNBCCH(string OCMDNBHCBEH, out double IMBDBDFDNLH)
	{
		try
		{
			IMEOMPEOGIK iMEOMPEOGIK = new IMEOMPEOGIK(OCMDNBHCBEH, FCBPBFMBPGL);
			IMBDBDFDNLH = iMEOMPEOGIK.MCJIKJFDIIN();
			return true;
		}
		catch
		{
			IMBDBDFDNLH = 0.0;
			return false;
		}
	}

	private static string LDODPLIDHMB(DarKovAVGCommandData IPGDKGJKDNO)
	{
		return IPGDKGJKDNO.GetResolved("assetPath", IPGDKGJKDNO.Get("Arg1"));
	}

	private static int OOCOIBFDPPE(string IMBDBDFDNLH, int HHENFOPAKGD)
	{
		if (!int.TryParse(IMBDBDFDNLH, out var result))
		{
			return HHENFOPAKGD;
		}
		return result;
	}

	public DAEMFKDMBDP(DarKovAVGDebugOverlay CEFKFDNLPOE, DarKovAVGPresentation NKEDDEKGPCA)
		: this(CEFKFDNLPOE, NKEDDEKGPCA, new NJNODALOCCK())
	{
	}

	private static string PBPBAGBMDNM(string IMBDBDFDNLH)
	{
		if (!string.Equals(IMBDBDFDNLH, "Right", StringComparison.OrdinalIgnoreCase) && !(IMBDBDFDNLH == "右"))
		{
			return "Left";
		}
		return "Right";
	}

	private bool COALNBOKCIJ(string OCMDNBHCBEH, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (string.IsNullOrWhiteSpace(OCMDNBHCBEH))
		{
			return true;
		}
		int num = OCMDNBHCBEH.IndexOf('=');
		if (num <= 0)
		{
			PGJKIKKCAPJ = "Param 表达式格式错误，应为 name=value，当前=" + OCMDNBHCBEH;
			return false;
		}
		string text = OCMDNBHCBEH.Substring(0, num).Trim();
		string text2 = OCMDNBHCBEH.Substring(num + 1).Trim();
		if (text.Length == 0)
		{
			PGJKIKKCAPJ = "Param 参数名为空，当前=" + OCMDNBHCBEH;
			return false;
		}
		if (EBOOCMNBCCH(text2, out var IMBDBDFDNLH))
		{
			FCBPBFMBPGL.set_Item(text, IMBDBDFDNLH.ToString("G17", CultureInfo.InvariantCulture));
		}
		else
		{
			FCBPBFMBPGL.set_Item(text, JLLJPPGNKPN(text2));
		}
		return true;
	}

	private static Color BCPJEEBHFKL(string IMBDBDFDNLH)
	{
		if (!string.Equals(IMBDBDFDNLH, "white", StringComparison.OrdinalIgnoreCase))
		{
			return Color.black;
		}
		return Color.white;
	}

	public void GIKALPBLELN()
	{
		EOOMNCKCGFA.FDNEIHLKGGJ();
		HCMDFLKEFBN.DBBOEIFBHIP();
	}

	public float ACEEPCKCKAC(string IMBDBDFDNLH, float HHENFOPAKGD = 0f)
	{
		if (string.IsNullOrWhiteSpace(IMBDBDFDNLH))
		{
			return HHENFOPAKGD;
		}
		return Mathf.Max(0f, EKOAOJBADPH(JLLJPPGNKPN(IMBDBDFDNLH), HHENFOPAKGD));
	}

	public bool DGFCIHCNDKP(DarKovAVGCommandData IPGDKGJKDNO, out float MKLGCENPBKL, out string PGJKIKKCAPJ)
	{
		IPADJCBKMDH(IPGDKGJKDNO);
		MKLGCENPBKL = EMNDFIBKDBE(IPGDKGJKDNO, "Arg6");
		PGJKIKKCAPJ = string.Empty;
		if (IPGDKGJKDNO == null || string.IsNullOrWhiteSpace(IPGDKGJKDNO.commandId))
		{
			return true;
		}
		string commandId = IPGDKGJKDNO.commandId;
		switch (commandId)
		{
		case "Character":
			return JENKBIPAGEH(IPGDKGJKDNO, out PGJKIKKCAPJ);
		case "CharacterExpression":
		{
			string oCMDNBHCBEH = EOKNGDNNOPM.NHLEDIGHAPC(IPGDKGJKDNO.Get("Arg2"));
			if (HCMDFLKEFBN.IGNGMPNENMA(IPGDKGJKDNO.Get("Arg1"), oCMDNBHCBEH, out PGJKIKKCAPJ))
			{
				return true;
			}
			if (!string.IsNullOrEmpty(PGJKIKKCAPJ))
			{
				return false;
			}
			PGJKIKKCAPJ = "CharacterExpression 未找到角色 name=" + IPGDKGJKDNO.Get("Arg1");
			return false;
		}
		case "CharacterOff":
		{
			string iMBDBDFDNLH = IPGDKGJKDNO.Get("Arg3");
			if (LDFONMICOOJ(iMBDBDFDNLH))
			{
				HCMDFLKEFBN.GAAMPHKHEIN(PBPBAGBMDNM(iMBDBDFDNLH));
			}
			else if (!HCMDFLKEFBN.MIIKDKMICJD(IPGDKGJKDNO.Get("Arg1")))
			{
				HCMDFLKEFBN.GAAMPHKHEIN("All");
			}
			return true;
		}
		case "Bg":
			return EOOMNCKCGFA.HBEJLGMIBMD(IPGDKGJKDNO.Get("Arg1"), LDODPLIDHMB(IPGDKGJKDNO), out PGJKIKKCAPJ);
		case "BgOff":
			EOOMNCKCGFA.NGBEMLFJFPM();
			return true;
		case "Sprite":
		{
			KOMJGMFFEKJ kOMJGMFFEKJ2 = DLPEADBMAJF(IPGDKGJKDNO);
			return EOOMNCKCGFA.JFDFLNNAEHD(IPGDKGJKDNO.Get("Arg1"), LDODPLIDHMB(IPGDKGJKDNO), GMMOMGEMNBG: false, new Vector2(EMNDFIBKDBE(IPGDKGJKDNO, "Arg4"), EMNDFIBKDBE(IPGDKGJKDNO, "Arg5")), kOMJGMFFEKJ2.MOLMKCBPIAH, kOMJGMFFEKJ2.BMPKMJAHGJB, kOMJGMFFEKJ2.NHPBMHOLNIJ, out PGJKIKKCAPJ);
		}
		case "SpriteOff":
			EOOMNCKCGFA.KGGMMKFDBLG(IPGDKGJKDNO.Get("Arg1"));
			return true;
		case "Particle":
		{
			KOMJGMFFEKJ kOMJGMFFEKJ = DLPEADBMAJF(IPGDKGJKDNO);
			float? cAOAPJAAPHP = null;
			if (IPNNKPBFKGF(IPGDKGJKDNO))
			{
				string resolved = IPGDKGJKDNO.GetResolved("targetCharacter");
				if (HCMDFLKEFBN.GLFMAKPPKDC(resolved, kOMJGMFFEKJ.MOLMKCBPIAH, out var CAOAPJAAPHP))
				{
					cAOAPJAAPHP = CAOAPJAAPHP;
				}
				else
				{
					Debug.LogWarning("[DarKovAVG] 通讯特效未匹配角色槽位，使用 Layer 横坐标。" + $" macro={IPGDKGJKDNO.sourceMacro}, character={resolved}, layer={kOMJGMFFEKJ.MOLMKCBPIAH}, x={kOMJGMFFEKJ.BMPKMJAHGJB.x}");
				}
			}
			return EOOMNCKCGFA.HAHEOJMIAFE(IPGDKGJKDNO.Get("Arg1"), LDODPLIDHMB(IPGDKGJKDNO), kOMJGMFFEKJ.MOLMKCBPIAH, kOMJGMFFEKJ.BMPKMJAHGJB, kOMJGMFFEKJ.NHPBMHOLNIJ, cAOAPJAAPHP, out PGJKIKKCAPJ);
		}
		case "AddEffect":
		{
			string text5 = IPGDKGJKDNO.Get("Arg2");
			string resolved2 = IPGDKGJKDNO.GetResolved("effectMaterialPath", "Assets/ArtsResource/Effect/AVG/" + text5 + ".mat");
			return HCMDFLKEFBN.MHOFNNLDAFO(IPGDKGJKDNO.Get("Arg1"), resolved2, out PGJKIKKCAPJ);
		}
		case "ParticleOff":
			EOOMNCKCGFA.KGGMMKFDBLG(IPGDKGJKDNO.Get("Arg1"));
			return true;
		case "SetItemAlpha":
			MKLGCENPBKL = EMNDFIBKDBE(IPGDKGJKDNO, "Arg6");
			if (EOOMNCKCGFA.BPBOHGOIJPA(IPGDKGJKDNO.Get("Arg1"), EMNDFIBKDBE(IPGDKGJKDNO, "Arg2", 1f), MKLGCENPBKL))
			{
				return true;
			}
			PGJKIKKCAPJ = "SetItemAlpha 未找到目标对象 name=" + IPGDKGJKDNO.Get("Arg1");
			return false;
		case "SetItemBlur":
			MKLGCENPBKL = EMNDFIBKDBE(IPGDKGJKDNO, "Arg6");
			if (EOOMNCKCGFA.DHCEFBGJOEN(IPGDKGJKDNO.Get("Arg1"), EMNDFIBKDBE(IPGDKGJKDNO, "Arg2")))
			{
				return true;
			}
			PGJKIKKCAPJ = "SetItemBlur 目标材质没有 Blur 属性 name=" + IPGDKGJKDNO.Get("Arg1");
			return false;
		case "GlobalFade":
			MKLGCENPBKL = EMNDFIBKDBE(IPGDKGJKDNO, "Arg6");
			EOOMNCKCGFA.NHDLLDILEED(BCPJEEBHFKL(IPGDKGJKDNO.Get("Arg1")), EMNDFIBKDBE(IPGDKGJKDNO, "Arg2"), MKLGCENPBKL);
			return true;
		case "ZoomCamera":
			MKLGCENPBKL = EMNDFIBKDBE(IPGDKGJKDNO, "Arg6");
			EOOMNCKCGFA.CDGALEINJKB(EMNDFIBKDBE(IPGDKGJKDNO, "Arg2", 1f), new Vector2(EMNDFIBKDBE(IPGDKGJKDNO, "Arg3"), EMNDFIBKDBE(IPGDKGJKDNO, "Arg4")), MKLGCENPBKL);
			return true;
		case "Bgm":
		case "Se":
		case "Ambient":
		case "StopBgm":
		case "StopSe":
		case "StopAmbient":
		case "ChangeSoundVolume":
			return GKOLDPGENGJ.DGFCIHCNDKP(IPGDKGJKDNO, out PGJKIKKCAPJ);
		case "Video":
			PBFFJGGCJIH.LLCFHNLCHIG(IPGDKGJKDNO.GetResolved("videoPath", IPGDKGJKDNO.Get("Arg1")), DMOMGLOICFB.eAVGPath);
			return true;
		case "PlotOver":
			return true;
		case "Wait":
			MKLGCENPBKL = EMNDFIBKDBE(IPGDKGJKDNO, "Arg6");
			return true;
		case "DisableClick":
			MKLGCENPBKL = EMNDFIBKDBE(IPGDKGJKDNO, "Arg6");
			return true;
		case "Communication":
			EOOMNCKCGFA.FEGHLMAHFOF(IPGDKGJKDNO.Get("Arg1"), IPGDKGJKDNO.Get("Arg2"));
			return true;
		case "SetUIFormat":
			if (HCMDFLKEFBN.APAOHNDOIHC(IPGDKGJKDNO.Get("Arg1")))
			{
				return true;
			}
			PGJKIKKCAPJ = "SetUIFormat 未找到 UI 格式节点 name=" + IPGDKGJKDNO.Get("Arg1");
			return false;
		case "ChangeMessageWindow":
			if (HCMDFLKEFBN.APAOHNDOIHC(IPGDKGJKDNO.Get("Arg1")))
			{
				return true;
			}
			PGJKIKKCAPJ = "ChangeMessageWindow 未找到 UI 节点 name=" + IPGDKGJKDNO.Get("Arg1");
			return false;
		case "GuiActive":
			if (HCMDFLKEFBN.LIMMJBHKMIH(IPGDKGJKDNO.Get("Arg1"), HMJGALHBBFB(IPGDKGJKDNO.Get("Arg2"), HHENFOPAKGD: true)))
			{
				return true;
			}
			if (EOOMNCKCGFA.IMNCDBMCHJP(IPGDKGJKDNO.Get("Arg1"), HMJGALHBBFB(IPGDKGJKDNO.Get("Arg2"), HHENFOPAKGD: true)))
			{
				return true;
			}
			PGJKIKKCAPJ = "GuiActive 未找到节点 name=" + IPGDKGJKDNO.Get("Arg1");
			return false;
		case "GuiFadeOut":
			MKLGCENPBKL = EMNDFIBKDBE(IPGDKGJKDNO, "Arg2");
			if (HCMDFLKEFBN.JAJDIGCGOLP(IPGDKGJKDNO.Get("Arg1"), 0f))
			{
				return true;
			}
			if (EOOMNCKCGFA.BPBOHGOIJPA(IPGDKGJKDNO.Get("Arg1"), 0f, MKLGCENPBKL))
			{
				return true;
			}
			PGJKIKKCAPJ = "GuiFadeOut 未找到 UI 节点 name=" + IPGDKGJKDNO.Get("Arg1");
			return false;
		case "ChangeLayer":
			if (EOOMNCKCGFA.NGNFANHPOLD(IPGDKGJKDNO.Get("Arg1"), string.Equals(IPGDKGJKDNO.Get("Arg3"), "Front", StringComparison.OrdinalIgnoreCase)))
			{
				return true;
			}
			PGJKIKKCAPJ = "ChangeLayer 未找到目标 name=" + IPGDKGJKDNO.Get("Arg1");
			return false;
		case "CustomCharacter":
			if (EOOMNCKCGFA.CMICDNJOMGJ(IPGDKGJKDNO.Get("Arg1"), new Vector2(EMNDFIBKDBE(IPGDKGJKDNO, "Arg4"), EMNDFIBKDBE(IPGDKGJKDNO, "Arg5")), 1f))
			{
				return true;
			}
			PGJKIKKCAPJ = "CustomCharacter 未找到目标 name=" + IPGDKGJKDNO.Get("Arg1");
			return false;
		case "LipSync":
			if (HCMDFLKEFBN.OGBCLGAODEG(IPGDKGJKDNO.Get("Arg1"), ECACABAAFDJ: true))
			{
				return true;
			}
			PGJKIKKCAPJ = "LipSync 未找到正在播放语音的角色 name=" + IPGDKGJKDNO.Get("Arg1");
			return false;
		case "LipSyncOff":
			if (HCMDFLKEFBN.OGBCLGAODEG(IPGDKGJKDNO.Get("Arg1"), ECACABAAFDJ: false))
			{
				return true;
			}
			PGJKIKKCAPJ = "LipSyncOff 未找到角色 name=" + IPGDKGJKDNO.Get("Arg1");
			return false;
		case "Param":
			return COALNBOKCIJ(IPGDKGJKDNO.Get("Arg1"), out PGJKIKKCAPJ);
		case "PlayCharAnim":
			if (HCMDFLKEFBN.MLDINDIIKHN(IPGDKGJKDNO.Get("Arg1"), IPGDKGJKDNO.Get("Arg2"), out PGJKIKKCAPJ))
			{
				return true;
			}
			if (!string.IsNullOrEmpty(PGJKIKKCAPJ))
			{
				return false;
			}
			if (EOOMNCKCGFA.CMLLDKOJABO(IPGDKGJKDNO.Get("Arg1"), IPGDKGJKDNO.Get("Arg2")))
			{
				return true;
			}
			PGJKIKKCAPJ = "PlayCharAnim 未找到 Animator name=" + IPGDKGJKDNO.Get("Arg1");
			return false;
		case "RuleFadeIn":
			MKLGCENPBKL = EMNDFIBKDBE(IPGDKGJKDNO, "Arg6");
			EOOMNCKCGFA.NHDLLDILEED(Color.black, 0f, MKLGCENPBKL);
			return true;
		case "RuleFadeOut":
			MKLGCENPBKL = EMNDFIBKDBE(IPGDKGJKDNO, "Arg6");
			EOOMNCKCGFA.NHDLLDILEED(Color.black, 1f, MKLGCENPBKL);
			return true;
		case "SetShader":
		{
			float iMBDBDFDNLH2 = ((OOCOIBFDPPE(IPGDKGJKDNO.Get("Arg4"), 0) != 0) ? 0f : EMNDFIBKDBE(IPGDKGJKDNO, "Arg3"));
			if (EOOMNCKCGFA.LCADCPBFPPK(IPGDKGJKDNO.Get("Arg1"), IPGDKGJKDNO.Get("Arg2"), iMBDBDFDNLH2))
			{
				return true;
			}
			PGJKIKKCAPJ = "SetShader 未找到目标材质 name=" + IPGDKGJKDNO.Get("Arg1") + ", property=" + IPGDKGJKDNO.Get("Arg2");
			return false;
		}
		case "SetShaderColor":
			MKLGCENPBKL = EMNDFIBKDBE(IPGDKGJKDNO, "Arg6");
			if (EOOMNCKCGFA.AJDNIGPHKAC(IPGDKGJKDNO.Get("Arg1"), IPGDKGJKDNO.Get("Arg2"), OMOENANOPDN(IPGDKGJKDNO.Get("Arg3")), OMOENANOPDN(IPGDKGJKDNO.Get("Arg4")), MKLGCENPBKL))
			{
				return true;
			}
			PGJKIKKCAPJ = "SetShaderColor 未找到目标材质 name=" + IPGDKGJKDNO.Get("Arg1") + ", property=" + IPGDKGJKDNO.Get("Arg2");
			return false;
		case "SetShaderFloat":
			MKLGCENPBKL = EMNDFIBKDBE(IPGDKGJKDNO, "Arg6");
			return GKODDJLCCEA(IPGDKGJKDNO, MKLGCENPBKL, out PGJKIKKCAPJ);
		case "SetTrigger":
			if (EOOMNCKCGFA.CMLLDKOJABO(IPGDKGJKDNO.Get("Arg1"), IPGDKGJKDNO.Get("Arg2")))
			{
				return true;
			}
			PGJKIKKCAPJ = "SetTrigger 未找到 Animator name=" + IPGDKGJKDNO.Get("Arg1");
			return false;
		case "Shake":
		{
			string text4 = IPGDKGJKDNO.Get("Arg1");
			float mKLGCENPBKL = EMNDFIBKDBE(IPGDKGJKDNO, "Duration", EMNDFIBKDBE(IPGDKGJKDNO, "Arg3", 1f));
			float fIKGBNBAOAI = EMNDFIBKDBE(IPGDKGJKDNO, "Interval");
			float pOCDAAGHMCP = EMNDFIBKDBE(IPGDKGJKDNO, "AmplitudeX", 15f);
			float jHEENGKIABB = EMNDFIBKDBE(IPGDKGJKDNO, "AmplitudeY");
			int gAEBINCMKIO = OOCOIBFDPPE(IPGDKGJKDNO.Get("Loops"), 0);
			if (HCMDFLKEFBN.DMGCHDGNCFG(text4, mKLGCENPBKL, fIKGBNBAOAI, pOCDAAGHMCP, jHEENGKIABB, gAEBINCMKIO) || EOOMNCKCGFA.BNOEJEOFLMI(text4, mKLGCENPBKL, fIKGBNBAOAI, pOCDAAGHMCP, jHEENGKIABB, gAEBINCMKIO))
			{
				return true;
			}
			PGJKIKKCAPJ = "Shake 未找到目标对象 name=" + text4;
			return false;
		}
		case "Tween":
		{
			Dictionary<string, string> dictionary = KPIBEDJBIGG(IPGDKGJKDNO.Get("Arg3"));
			MKLGCENPBKL = (dictionary.TryGetValue("time", out var value) ? EKOAOJBADPH(value) : EMNDFIBKDBE(IPGDKGJKDNO, "Arg6"));
			float num = EKOAOJBADPH(dictionary.TryGetValue("x", out var value2) ? value2 : "0");
			float num2 = EKOAOJBADPH(dictionary.TryGetValue("y", out var value3) ? value3 : "0");
			string text2 = IPGDKGJKDNO.Get("Arg2");
			string text3 = IPGDKGJKDNO.Get("Arg1");
			if (text2.IndexOf("ShakePosition", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("PunchPosition", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (HCMDFLKEFBN.DMGCHDGNCFG(text3, MKLGCENPBKL, 0f, num, num2, 1) || EOOMNCKCGFA.BNOEJEOFLMI(text3, MKLGCENPBKL, 0f, num, num2, 1))
				{
					return true;
				}
			}
			else if (text2.IndexOf("ColorTo", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				float nCAKKBGLALN = EKOAOJBADPH(dictionary.TryGetValue("alpha", out var value4) ? value4 : "1", 1f);
				if (HCMDFLKEFBN.FKNACDLFHNG(text3, nCAKKBGLALN, MKLGCENPBKL) || EOOMNCKCGFA.BPBOHGOIJPA(text3, nCAKKBGLALN, MKLGCENPBKL))
				{
					return true;
				}
			}
			else if (text2.IndexOf("ColorFrom", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				float nCAKKBGLALN2 = EKOAOJBADPH(dictionary.TryGetValue("alpha", out var value5) ? value5 : "0");
				if (HCMDFLKEFBN.HBLJFPFINAF(text3, nCAKKBGLALN2, MKLGCENPBKL) || EOOMNCKCGFA.OCEOOCFHGLB(text3, nCAKKBGLALN2, MKLGCENPBKL))
				{
					return true;
				}
			}
			else if (text2.IndexOf("ScaleTo", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				float? fBLKFLFEGKO = null;
				float? aKLJBIAOCOD = null;
				if (dictionary.TryGetValue("scale", out var value6))
				{
					float value7 = EKOAOJBADPH(value6, 1f);
					fBLKFLFEGKO = value7;
					aKLJBIAOCOD = value7;
				}
				else
				{
					if (dictionary.TryGetValue("x", out var value8))
					{
						fBLKFLFEGKO = EKOAOJBADPH(value8, 1f);
					}
					if (dictionary.TryGetValue("y", out var value9))
					{
						aKLJBIAOCOD = EKOAOJBADPH(value9, 1f);
					}
				}
				if (HCMDFLKEFBN.JFIKLHEIBIF(text3, fBLKFLFEGKO, aKLJBIAOCOD, MKLGCENPBKL) || EOOMNCKCGFA.EMNCNMBACCD(text3, fBLKFLFEGKO, aKLJBIAOCOD, MKLGCENPBKL))
				{
					return true;
				}
			}
			else if (text2.IndexOf("ScaleFrom", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				float num3 = EKOAOJBADPH(dictionary.TryGetValue("x", out var value10) ? value10 : "1", 1f);
				float y = (dictionary.TryGetValue("y", out var value11) ? EKOAOJBADPH(value11, num3) : num3);
				Vector2 nLEPJEHDPIN = new Vector2(num3, y);
				if (HCMDFLKEFBN.MHPJLMAGLHK(text3, nLEPJEHDPIN, MKLGCENPBKL) || EOOMNCKCGFA.AAKBLCPEIDI(text3, nLEPJEHDPIN, MKLGCENPBKL))
				{
					return true;
				}
			}
			else if (text2.IndexOf("MoveTo", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (HCMDFLKEFBN.DBKMEDNILIF(text3, new Vector2(num, num2), MKLGCENPBKL) || EOOMNCKCGFA.PANNDKHIFJE(text3, new Vector2(num, num2), MKLGCENPBKL))
				{
					return true;
				}
			}
			else if (text2.IndexOf("MoveFrom", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (HCMDFLKEFBN.NDBDMADLOCI(text3, new Vector2(num, num2), MKLGCENPBKL) || EOOMNCKCGFA.JFBFMKHAOMO(text3, new Vector2(num, num2), MKLGCENPBKL))
				{
					return true;
				}
			}
			else if (EOOMNCKCGFA.LCBCDHHELOD(text3, new Vector2(num, num2), 1f, MKLGCENPBKL))
			{
				return true;
			}
			PGJKIKKCAPJ = "Tween 未找到目标对象或不支持类型 name=" + text3 + ", type=" + text2;
			return false;
		}
		case "TweenOff":
		{
			string text = IPGDKGJKDNO.Get("Arg1");
			HCMDFLKEFBN.CJDHPMOONNO(text);
			EOOMNCKCGFA.NDEPLDIBLCL(text);
			return true;
		}
		default:
			PGJKIKKCAPJ = "未注册运行时指令 Handler: " + commandId;
			return false;
		}
	}

	private static float EMNDFIBKDBE(DarKovAVGCommandData IPGDKGJKDNO, string JJHIEGJDPCP, float HHENFOPAKGD = 0f)
	{
		return EMNDFIBKDBE(IPGDKGJKDNO.Get(JJHIEGJDPCP), HHENFOPAKGD);
	}

	private static bool LBGFIIOAFHJ(string EAOCOPKFKBH)
	{
		//IL_000d: Invalid comparison between Unknown and I8
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_005e: Invalid comparison between Unknown and I4
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_005e->IL005e: Incompatible stack heights: 0 vs 1
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_000f: Stack underflow*/ >= checked((long)/*Error near IL_000d: Stack underflow*/))
		{
			uint num;
			if (/*Error near IL_0011: Stack underflow*/ == /*Error near IL_0011: Stack underflow*/)
			{
				checked
				{
					if (/*Error near IL_0013: Stack underflow*/ <= /*Error near IL_0013: Stack underflow*/)
					{
						_ = (nint)/*Error near IL_0014: Stack underflow*/;
						/*Error near IL_0014: Unknown opcode: 0xBF*/;
					}
					if (/*Error near IL_0058: Stack underflow*/ <= /*Error near IL_0058: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
				}
				if ((int)/*Error near IL_005e: Stack underflow*/ <= 3)
				{
					/*Error: Invalid branch target*/;
				}
			}
			else
			{
				if ((int)/*Error near IL_0052: Stack underflow*/ > (int)checked((uint)/*Error near IL_0050: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0054: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				num = checked((uint)5134445790029361459L);
			}
			if ((int)/*Error near IL_0060: Stack underflow*/ > (int)num)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2.2034633761916724E-192;
			/*Error: End of method reached without returning.*/;
		}
		/*Error near IL_0040: Unknown opcode: 0xEF*/;
	}

	private static KOMJGMFFEKJ DLPEADBMAJF(DarKovAVGCommandData IPGDKGJKDNO)
	{
		string text = IPGDKGJKDNO.GetResolved("layerName", IPGDKGJKDNO.Get("Arg3")).Trim();
		KOMJGMFFEKJ kOMJGMFFEKJ = NCIPNNPPFJN(text);
		return new KOMJGMFFEKJ(text, new Vector2(EMNDFIBKDBE(IPGDKGJKDNO.GetResolved("layerX"), kOMJGMFFEKJ.BMPKMJAHGJB.x), EMNDFIBKDBE(IPGDKGJKDNO.GetResolved("layerY"), kOMJGMFFEKJ.BMPKMJAHGJB.y)), OOCOIBFDPPE(IPGDKGJKDNO.GetResolved("layerOrder"), kOMJGMFFEKJ.NHPBMHOLNIJ));
	}

	private void IPADJCBKMDH(DarKovAVGCommandData IPGDKGJKDNO)
	{
		if (IPGDKGJKDNO?.parameters == null || string.Equals(IPGDKGJKDNO.commandId, "Param", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		foreach (string item in new List<string>(IPGDKGJKDNO.parameters.Keys))
		{
			IPGDKGJKDNO.parameters.set_Item(item, JLLJPPGNKPN(IPGDKGJKDNO.parameters.get_Item(item)));
		}
	}

	public static bool ALCJBGEJJBM(string MCJOHLMBEGA)
	{
		IKAPNAHFOME CS_0024_003C_003E8__locals2 = new IKAPNAHFOME();
		CS_0024_003C_003E8__locals2.commandId = MCJOHLMBEGA;
		return Array.Exists(DCMPEMHIDMP, (string id) => string.Equals(id, CS_0024_003C_003E8__locals2.commandId, StringComparison.OrdinalIgnoreCase));
	}

	private static KOMJGMFFEKJ NCIPNNPPFJN(string ILCCKGIIDBC)
	{
		return ILCCKGIIDBC switch
		{
			"物品左" => new KOMJGMFFEKJ(ILCCKGIIDBC, new Vector2(-300f, 300f), 200), 
			"物品中" => new KOMJGMFFEKJ(ILCCKGIIDBC, new Vector2(0f, 300f), 200), 
			"物品右" => new KOMJGMFFEKJ(ILCCKGIIDBC, new Vector2(300f, 300f), 200), 
			"物品左-二级" => new KOMJGMFFEKJ(ILCCKGIIDBC, new Vector2(-300f, -300f), 200), 
			"物品中-二级" => new KOMJGMFFEKJ(ILCCKGIIDBC, new Vector2(0f, -300f), 200), 
			"物品右-二级" => new KOMJGMFFEKJ(ILCCKGIIDBC, new Vector2(300f, -300f), 200), 
			_ => new KOMJGMFFEKJ(ILCCKGIIDBC, Vector2.zero, 0), 
		};
	}

	private static bool HMJGALHBBFB(string IMBDBDFDNLH, bool HHENFOPAKGD)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Unknown opcode: 0xC1*/;
	}

	private string JLLJPPGNKPN(string IMBDBDFDNLH)
	{
		if (string.IsNullOrWhiteSpace(IMBDBDFDNLH))
		{
			return IMBDBDFDNLH ?? string.Empty;
		}
		string text = IMBDBDFDNLH.Trim();
		if (text.get_Chars(0) == '&')
		{
			string key = text.Substring(1);
			if (!FCBPBFMBPGL.TryGetValue(key, out var value))
			{
				return "0";
			}
			return value;
		}
		return IMBDBDFDNLH;
	}

	private bool JENKBIPAGEH(DarKovAVGCommandData DMLAAAJAFLL, out string PGJKIKKCAPJ)
	{
		string text = DMLAAAJAFLL.Get("Arg2");
		string resolved = DMLAAAJAFLL.GetResolved("advPattern", EOKNGDNNOPM.NHLEDIGHAPC(text));
		DarKovAVGCommand iPGDKGJKDNO = new DarKovAVGCommand
		{
			type = "ShowLive2D",
			advCharacterName = DMLAAAJAFLL.GetResolved("advCharacterName", DMLAAAJAFLL.Get("Arg1")),
			advPattern = resolved,
			expression = resolved,
			expressionSequence = text,
			position = PBPBAGBMDNM(DMLAAAJAFLL.Get("Arg3", "Left")),
			prefabPath = DMLAAAJAFLL.GetResolved("prefabPath"),
			femalePrefabPath = DMLAAAJAFLL.GetResolved("femalePrefabPath"),
			advNameText = DMLAAAJAFLL.GetResolved("advNameText"),
			expressionIndex = OOCOIBFDPPE(DMLAAAJAFLL.GetResolved("expressionIndex"), -1),
			motion = DMLAAAJAFLL.GetResolved("motion"),
			motionLoop = HMJGALHBBFB(DMLAAAJAFLL.GetResolved("motionLoop"), HHENFOPAKGD: true),
			advX = EMNDFIBKDBE(DMLAAAJAFLL.GetResolved("advX")),
			advY = EMNDFIBKDBE(DMLAAAJAFLL.GetResolved("advY")),
			advZ = EMNDFIBKDBE(DMLAAAJAFLL.GetResolved("advZ")),
			advPivotX = EMNDFIBKDBE(DMLAAAJAFLL.GetResolved("advPivotX"), 0.5f),
			advPivotY = EMNDFIBKDBE(DMLAAAJAFLL.GetResolved("advPivotY"), 0.5f),
			advScale = EMNDFIBKDBE(DMLAAAJAFLL.GetResolved("advScale"), 1f),
			renderTextureMode = DMLAAAJAFLL.GetResolved("renderTextureMode"),
			renderRectX = EMNDFIBKDBE(DMLAAAJAFLL.GetResolved("renderRectX")),
			renderRectY = EMNDFIBKDBE(DMLAAAJAFLL.GetResolved("renderRectY")),
			renderRectWidth = EMNDFIBKDBE(DMLAAAJAFLL.GetResolved("renderRectWidth"), 800f),
			renderRectHeight = EMNDFIBKDBE(DMLAAAJAFLL.GetResolved("renderRectHeight"), 800f),
			renderTextureScale = EMNDFIBKDBE(DMLAAAJAFLL.GetResolved("renderTextureScale"), 1f)
		};
		return HCMDFLKEFBN.EGAGJCAPPKG(iPGDKGJKDNO, out PGJKIKKCAPJ);
	}

	private static Dictionary<string, string> KPIBEDJBIGG(string IMBDBDFDNLH)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (Match item in Regex.Matches(IMBDBDFDNLH ?? string.Empty, "([A-Za-z_][A-Za-z0-9_]*)\\s*=\\s*([^\\s,;]+)"))
		{
			dictionary.set_Item(item.Groups.get_Item(1).Value, item.Groups.get_Item(2).Value);
		}
		return dictionary;
	}

	private static bool IPNNKPBFKGF(DarKovAVGCommandData IPGDKGJKDNO)
	{
		if (!string.Equals(IPGDKGJKDNO.GetResolved("communicationAnchor"), "Character", StringComparison.OrdinalIgnoreCase))
		{
			return LBGFIIOAFHJ(IPGDKGJKDNO.sourceMacro);
		}
		return true;
	}

	private static Color OMOENANOPDN(string IMBDBDFDNLH)
	{
		if (!ColorUtility.TryParseHtmlString(IMBDBDFDNLH, out var color))
		{
			return Color.white;
		}
		return color;
	}

	private float EKOAOJBADPH(string OCMDNBHCBEH, float HHENFOPAKGD = 0f)
	{
		if (!EBOOCMNBCCH(OCMDNBHCBEH, out var IMBDBDFDNLH))
		{
			return EMNDFIBKDBE(OCMDNBHCBEH, HHENFOPAKGD);
		}
		return (float)IMBDBDFDNLH;
	}

	private static float EMNDFIBKDBE(string IMBDBDFDNLH, float HHENFOPAKGD = 0f)
	{
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0005: Stack underflow*/ <= (int)((byte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0015: Stack underflow*/ <= 3)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0018: Stack underflow*/ != 2)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private static bool LDFONMICOOJ(string IMBDBDFDNLH)
	{
		if (!string.Equals(IMBDBDFDNLH, "Left", StringComparison.OrdinalIgnoreCase) && !string.Equals(IMBDBDFDNLH, "Right", StringComparison.OrdinalIgnoreCase) && !string.Equals(IMBDBDFDNLH, "左", StringComparison.Ordinal) && !string.Equals(IMBDBDFDNLH, "右", StringComparison.Ordinal))
		{
			return string.Equals(IMBDBDFDNLH, "All", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	internal DAEMFKDMBDP(DarKovAVGDebugOverlay CEFKFDNLPOE, DarKovAVGPresentation NKEDDEKGPCA, LIDFFAJJMIN GAOLLCBEAPP)
	{
		HCMDFLKEFBN = CEFKFDNLPOE;
		EOOMNCKCGFA = NKEDDEKGPCA;
		GKOLDPGENGJ = GAOLLCBEAPP;
	}

	private bool GKODDJLCCEA(DarKovAVGCommandData IPGDKGJKDNO, float MKLGCENPBKL, out string PGJKIKKCAPJ)
	{
		PACOCOGMEAN CS_0024_003C_003E8__locals5 = new PACOCOGMEAN();
		string text = IPGDKGJKDNO.Get("Arg1");
		CS_0024_003C_003E8__locals5.property = IPGDKGJKDNO.Get("Arg2");
		List<GameObject> list = HCMDFLKEFBN.HHFOKILAPHL(text).Concat(EOOMNCKCGFA.HHFOKILAPHL(text)).Distinct()
			.ToList();
		if (CS_0024_003C_003E8__locals5.property != "_DarkRampMask" && CS_0024_003C_003E8__locals5.property != "_MaskHeight")
		{
			list = list.Where((GameObject target) => DarKovAVGShaderTween.MBDFKOOLMEK(target).Any((Graphic graphic) => graphic.material != null && graphic.material.HasProperty(CS_0024_003C_003E8__locals5.property))).ToList();
		}
		PGJKIKKCAPJ = string.Empty;
		if (list.Count == 0)
		{
			PGJKIKKCAPJ = "SetShaderFloat 未找到目标 name=" + text + ", property=" + IPGDKGJKDNO.Get("Arg2");
			return false;
		}
		foreach (GameObject item in list)
		{
			if (!DarKovAVGShaderTween.AEHJKHEBCMB(item, CS_0024_003C_003E8__locals5.property, EMNDFIBKDBE(IPGDKGJKDNO, "Arg3"), EMNDFIBKDBE(IPGDKGJKDNO, "Arg4"), MKLGCENPBKL, out PGJKIKKCAPJ))
			{
				return false;
			}
		}
		return true;
	}

	public void HHBIKEHCDKD()
	{
		GKOLDPGENGJ.HHBIKEHCDKD();
		FCBPBFMBPGL.Clear();
	}
}
