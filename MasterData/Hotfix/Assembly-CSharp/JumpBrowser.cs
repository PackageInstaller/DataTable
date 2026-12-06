using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using LogEngine;
using MICASDK;
using UnityEngine;
using UnityEngine.Networking;
using ZenFulcrum.EmbeddedBrowser;

[RequireComponent(typeof(Browser))]
public class JumpBrowser : MonoBehaviour, INewWindowHandler
{
	[CompilerGenerated]
	private sealed class NEDHJONPDOI
	{
		public JIPGEIIMFKB jumpData;

		internal void COKDBDOBAMK(object _)
		{
			Singleton<AccountNetCmdHandler>.Instance.MBEJMLEEJLB(jumpData.IDFIBFNELBG);
		}

		public NEDHJONPDOI()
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

	private Action JCLBFDFOFCF;

	private Browser HIOIDEBHHJA;

	private float BNECODLLOGD;

	private float KCCLACFONDJ = 2f;

	private void IHBMBKCMDBI(JSONNode FJOHFBDLKDH)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		if (FJOHFBDLKDH.Count < 1)
		{
			Debug.LogError("红点公告刷新异常");
			return;
		}
		JSONNode val = FJOHFBDLKDH[0];
		if ((int)val.Type != 1)
		{
			Debug.LogError("红点公告刷新异常，参数类型不是String");
		}
		FMEBAMIBCNF.DAMHGBOPMNJ(JSONNode.op_Implicit(val));
	}

	private void PLFOPFOFPGC(JSONNode FJOHFBDLKDH)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		if (FJOHFBDLKDH.Count < 1)
		{
			Debug.LogError("红点公告刷新异常");
			return;
		}
		JSONNode val = FJOHFBDLKDH[0];
		if ((int)val.Type != 2)
		{
			Debug.LogError("红点公告刷新异常，参数类型不是Number");
		}
		FMEBAMIBCNF.PEAGHKKCNJP(JSONNode.op_Implicit(val));
	}

	public void Start()
	{
		HIOIDEBHHJA = GetComponent<Browser>();
		if (!((UnityEngine.Object)(object)HIOIDEBHHJA == null))
		{
			BNECODLLOGD = 0f;
			HIOIDEBHHJA.SetNewWindowHandler((NewWindowAction)3, (INewWindowHandler)(object)this);
			HIOIDEBHHJA.onLoad += IMOHKHBJLEJ;
		}
	}

	private void IMOHKHBJLEJ(JSONNode HPPOHCEFJJG)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		if (!((UnityEngine.Object)(object)HIOIDEBHHJA == null))
		{
			HIOIDEBHHJA.RegisterFunction("gfReadPost", (JSCallback)PLFOPFOFPGC);
			HIOIDEBHHJA.RegisterFunction("gfSyncAllRedpoint", (JSCallback)IHBMBKCMDBI);
		}
	}

	private void PAEJEGEMHDM(Browser NMMILDIJDLE, string GNKLLPNIDPJ)
	{
		int num = GNKLLPNIDPJ.IndexOf("?");
		if (num < 0)
		{
			NMMILDIJDLE.Url = GNKLLPNIDPJ;
			return;
		}
		string text = GNKLLPNIDPJ.Substring(0, num);
		string text2 = GNKLLPNIDPJ.Substring(num + 1);
		if (!text.Equals("https://gf2.sunborngame.com/"))
		{
			NMMILDIJDLE.Url = GNKLLPNIDPJ;
			return;
		}
		IEnumerable<string[]> source = from s in text2.Split(FOLNGIKNDAM.BMBICLNFCJL)
			select s.Split('=');
		string[] array = source.FirstOrDefault((string[] s) => s[0].Equals("notice_id"));
		string[] array2 = source.FirstOrDefault((string[] s) => s[0].Equals("jump_type_id"));
		string[] array3 = source.FirstOrDefault((string[] s) => s[0].Equals("jump_id"));
		source.FirstOrDefault((string[] s) => s[0].Equals("jump_arg"));
		string[] array4 = source.FirstOrDefault((string[] s) => s[0].Equals("jump_url"));
		string[] array5 = source.FirstOrDefault((string[] s) => s[0].Equals("type"));
		source.FirstOrDefault((string[] s) => s[0].Equals("id"));
		string[] array6 = source.FirstOrDefault((string[] s) => s[0].Equals("close"));
		string[] array7 = source.FirstOrDefault((string[] s) => s[0].Equals("url"));
		if (array2 != null && array2.Length != 0)
		{
			string text3 = string.Empty;
			if (array4 != null && array4.Length > 1)
			{
				text3 = UnityWebRequest.UnEscapeURL(array4[1]);
			}
			int num2 = int.Parse(array2[1]);
			if (array.Length > 1)
			{
				Singleton<ONBHCLCNKEA>.Instance.GNFEBHGFGMG(int.Parse(array[1]), num2);
			}
			else
			{
				LoggerHelper.Error("跳转打点异常 没有来源公告" + num2);
			}
			switch (num2)
			{
			case 1:
			{
				if (array3 == null || array3.Length <= 1)
				{
					break;
				}
				NEDHJONPDOI CS_0024_003C_003E8__locals5 = new NEDHJONPDOI();
				CS_0024_003C_003E8__locals5.jumpData = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(int.Parse(array3[1]));
				if (CS_0024_003C_003E8__locals5.jumpData == null)
				{
					break;
				}
				if (CS_0024_003C_003E8__locals5.jumpData.IDFIBFNELBG == 0 || Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(CS_0024_003C_003E8__locals5.jumpData.IDFIBFNELBG))
				{
					if (Time.time - BNECODLLOGD >= KCCLACFONDJ)
					{
						BNECODLLOGD = Time.time;
						Singleton<MessageSystemEx>.Instance.SendMessage(1382u, null);
						Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(int.Parse(array3[1]));
					}
				}
				else
				{
					Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object _) =>
					{
						Singleton<AccountNetCmdHandler>.Instance.MBEJMLEEJLB(CS_0024_003C_003E8__locals5.jumpData.IDFIBFNELBG);
					});
				}
				break;
			}
			case 2:
				if (!string.IsNullOrEmpty(text3))
				{
					ClientTools.OpenURL(text3);
				}
				break;
			case 3:
				if (!string.IsNullOrEmpty(text3))
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1452u, null);
					HELGKFALMAF.FJCKNDEFDKB(text3, DBCBNIIACHO.Video);
				}
				break;
			case 4:
			{
				if (string.IsNullOrEmpty(text3))
				{
					break;
				}
				GameSettingConfig.GetULong("UID", 0uL);
				bool flag = false;
				string text4 = text3;
				for (int num3 = 0; num3 < text4.Length; num3++)
				{
					if (text4.get_Chars(num3).Equals('?'))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					HELGKFALMAF.FJCKNDEFDKB(text3 + "&token=" + PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token), (!LOPMFJMEELF.LABKLALAFLF(text3)) ? DBCBNIIACHO.OutSourceURL : DBCBNIIACHO.Normal);
				}
				else
				{
					HELGKFALMAF.FJCKNDEFDKB(text3 + "?token=" + PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token), (!LOPMFJMEELF.LABKLALAFLF(text3)) ? DBCBNIIACHO.OutSourceURL : DBCBNIIACHO.Normal);
				}
				break;
			}
			case 5:
				if (!string.IsNullOrEmpty(text3))
				{
					HELGKFALMAF.FJCKNDEFDKB(LOPMFJMEELF.JEDJFHCAEMB(text3), DBCBNIIACHO.OutSourceURL);
				}
				break;
			default:
				if (!string.IsNullOrEmpty(text3))
				{
					HELGKFALMAF.FJCKNDEFDKB(text3 + "?token=" + Singlet<PlatformLoginManager>.Instance.Token);
				}
				break;
			}
		}
		else
		{
			if (array5 != null && array5.Length != 0)
			{
				return;
			}
			if (array6 != null && array6.Length != 0)
			{
				if (int.Parse(array6[1]) == 1)
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIPostBrowser);
				}
			}
			else if (array7 != null && array7.Length != 0)
			{
				MFMAEODFJAJ.LGKLADOCGEA(array7[1]);
			}
			else if (!string.IsNullOrEmpty(Singlet<PlatformLoginManager>.Instance.Token))
			{
				HELGKFALMAF.FJCKNDEFDKB(GNKLLPNIDPJ + "&token=" + PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token));
			}
		}
	}

	public static string PMPPMDLOMOA(string EFBNCCHMFCE)
	{
		StringBuilder stringBuilder = new StringBuilder();
		byte[] bytes = Encoding.UTF8.GetBytes(EFBNCCHMFCE);
		for (int i = 0; i < bytes.Length; i++)
		{
			stringBuilder.Append("%" + Convert.ToString(bytes[i], 16));
		}
		return stringBuilder.ToString();
	}

	private static string CJJKEMJCGMN(string FMBBPDFFBOA)
	{
		if (string.IsNullOrEmpty(FMBBPDFFBOA))
		{
			return string.Empty;
		}
		int num = FMBBPDFFBOA.IndexOf("?");
		if (num < 0)
		{
			return UnityWebRequest.UnEscapeURL(FMBBPDFFBOA);
		}
		string s = FMBBPDFFBOA.Substring(0, num);
		string arg = FMBBPDFFBOA.Substring(num + 1);
		return $"{UnityWebRequest.UnEscapeURL(s)}?{arg}";
	}

	public Browser CreateBrowser(Browser NMMILDIJDLE, string GNKLLPNIDPJ)
	{
		PAEJEGEMHDM(NMMILDIJDLE, GNKLLPNIDPJ);
		return null;
	}
}
