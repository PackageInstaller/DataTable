using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BHDHEPPOANN : LCJIEFKDFPH
{
	[CompilerGenerated]
	private sealed class JPGMLHEAKBF
	{
		public BHDHEPPOANN _003C_003E4__this;

		public IPEDFCLPJCD pvpCmdData;

		public JKDALJHGKOK lastPvpSeasonData;

		internal unsafe void MHBELALDCKF()
		{
			bool flag = Singleton<FMGKANMIAHD>.Instance.JGDEDKIMMOI(30u, out var _);
			double num = Singleton<FMGKANMIAHD>.Instance.BIPOBBBCJGD();
			_003C_003E4__this.MJGHOBJHODN.text = ((Math.Abs(Math.Floor(num) - num) < double.Epsilon) ? string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260215), (int)num) : string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260215), num));
			if (pvpCmdData.IIFCEJIKOHG)
			{
				DOTween.To((float value) =>
				{
					//IL_0004: Invalid comparison between Unknown and I
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((nint)/*Error near IL_0006: Stack underflow*/ != *(byte*)(nint)/*Error near IL_0003: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = /*Error near IL_0008: Stack underflow*/* (nint)(*(IntPtr*)(nint)/*Error near IL_0007: Stack underflow*/);
					/*Error near IL_0008: Unknown opcode: 0xE7*/;
				}, _003C_003E4__this.CDNKGFIECBB, 1f, 1f * (1f - _003C_003E4__this.CDNKGFIECBB)).SetAutoKill(autoKillOnCompletion: true).Play()
					.OnComplete(() =>
					{
						//IL_0002: Invalid comparison between Unknown and I
						if ((nint)/*Error near IL_0004: Stack underflow*/ <= (nint)6)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0009: Invalid branch target*/;
					});
				_003C_003E4__this.ACCBLNKNKJM = pvpCmdData.ICIJDPMKLJG - (lastPvpSeasonData.IHNCFNKFHGH - pvpCmdData.NNJMLBBACBL);
				DOTween.To((float value) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = *(short*)(nint)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xE7*/;
				}, pvpCmdData.ICIJDPMKLJG, _003C_003E4__this.ACCBLNKNKJM, 1f).SetAutoKill(autoKillOnCompletion: true).Play();
				_003C_003E4__this.OPMCAAFEACI.gameObject.SetActive(flag);
				Singleton<IPEDFCLPJCD>.Instance.PBMOJMDGKKI(Singleton<IPEDFCLPJCD>.Instance.AKKIFFODMBJ, _003C_003E4__this.GCLAMIDCKEG, _003C_003E4__this.EGMJHKAAIDG);
				Singleton<IPEDFCLPJCD>.Instance.CNHABJBBFJI(Singleton<IPEDFCLPJCD>.Instance.AKKIFFODMBJ, _003C_003E4__this.OCNNJIPGHLC);
				return;
			}
			_003C_003E4__this.OPMCAAFEACI.gameObject.SetActive(flag && Math.Abs(_003C_003E4__this.HKILCBIGPDC - _003C_003E4__this.CDNKGFIECBB) > float.Epsilon);
			DOTween.To((float value) =>
			{
				//IL_0004: Invalid comparison between Unknown and I
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0006: Stack underflow*/ != *(byte*)(nint)/*Error near IL_0003: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0008: Stack underflow*/* (nint)(*(IntPtr*)(nint)/*Error near IL_0007: Stack underflow*/);
				/*Error near IL_0008: Unknown opcode: 0xE7*/;
			}, _003C_003E4__this.CDNKGFIECBB, _003C_003E4__this.HKILCBIGPDC, 1f).SetAutoKill(autoKillOnCompletion: true).Play();
			DOTween.To((float value) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(short*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xE7*/;
			}, pvpCmdData.ICIJDPMKLJG, 0f, 1f).SetAutoKill(autoKillOnCompletion: true).Play()
				.OnComplete(() =>
				{
					_003C_003E4__this.ALECGJNLLNK.gameObject.SetActive(value: false);
					_003C_003E4__this.OPMCAAFEACI.gameObject.SetActive(value: false);
				});
			Singleton<IPEDFCLPJCD>.Instance.PBMOJMDGKKI(Singleton<IPEDFCLPJCD>.Instance.CHKKFHNDLNA.JJDBINEHHEK, _003C_003E4__this.GCLAMIDCKEG, _003C_003E4__this.EGMJHKAAIDG);
			Singleton<IPEDFCLPJCD>.Instance.CNHABJBBFJI(Singleton<IPEDFCLPJCD>.Instance.CHKKFHNDLNA.JJDBINEHHEK, _003C_003E4__this.OCNNJIPGHLC);
		}

		internal unsafe void PAFDINKFOHP(float value)
		{
			//IL_0004: Invalid comparison between Unknown and I
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0006: Stack underflow*/ != *(byte*)(nint)/*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0008: Stack underflow*/* (nint)(*(IntPtr*)(nint)/*Error near IL_0007: Stack underflow*/);
			/*Error near IL_0008: Unknown opcode: 0xE7*/;
		}

		internal unsafe void FDLHJAMEDJG(float value)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(short*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xE7*/;
		}

		internal unsafe void NNPGPJGHMOD(float value)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(short*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xE7*/;
		}

		internal unsafe void FMGHCHNIGIF(float value)
		{
			//IL_0004: Invalid comparison between Unknown and I
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0006: Stack underflow*/ != *(byte*)(nint)/*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0008: Stack underflow*/* (nint)(*(IntPtr*)(nint)/*Error near IL_0007: Stack underflow*/);
			/*Error near IL_0008: Unknown opcode: 0xE7*/;
		}

		internal void LLGIGHIACDN()
		{
			_003C_003E4__this.ALECGJNLLNK.gameObject.SetActive(value: false);
			_003C_003E4__this.OPMCAAFEACI.gameObject.SetActive(value: false);
		}

		public JPGMLHEAKBF()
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

		internal void AHJGIHDPLNG(object o)
		{
			MHBELALDCKF();
		}
	}

	public LuaBindingNew CHGDHFKLIFB;

	public Transform KMJIHGABOMM;

	private Transform NFKIDPLLFGA;

	private Transform JDDFHDLEILD;

	private Transform GFKAKJMGIHB;

	public Animator EOBHELMIIEL;

	public readonly Image MOADEILKMGP;

	public readonly Image AKMOFPMJPGL;

	public readonly Image GCLAMIDCKEG;

	public readonly Image EGMJHKAAIDG;

	public readonly Text ALECGJNLLNK;

	public readonly Text NNPJPNINPGD;

	public readonly Image OCNNJIPGHLC;

	public readonly Text IDBLPEJIIMM;

	public readonly Text GHLMMBBOHDM;

	public readonly Text BAAIHNNPGNF;

	public readonly Transform OPMCAAFEACI;

	public readonly Text MJGHOBJHODN;

	private AJKNCHEJGEA DEPDHNIBCJB;

	private Tweener ELDIFPNJABD;

	private float CDNKGFIECBB;

	private float HKILCBIGPDC;

	private int ACCBLNKNKJM;

	public new Transform HHACCHJFOGN => JDDFHDLEILD;

	public new Transform IHOIBCLNMCD => NFKIDPLLFGA;

	public new Transform MNCKFADLBHH => GFKAKJMGIHB;

	[CompilerGenerated]
	private void DBONCEJPIBF()
	{
		ALECGJNLLNK.gameObject.SetActive(value: false);
		OPMCAAFEACI.gameObject.SetActive(value: false);
	}

	public override void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1143u, JMBNKBDHCOI);
		DEPDHNIBCJB?.OFCHJEBIIKP();
		if (KMJIHGABOMM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KMJIHGABOMM.gameObject);
		}
	}

	[CompilerGenerated]
	private void EKBBGGNLNCE(float IMBDBDFDNLH)
	{
		ALECGJNLLNK.text = "+" + Mathf.FloorToInt(IMBDBDFDNLH);
	}

	private void JMBNKBDHCOI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		AKMOFPMJPGL.fillAmount = 0f;
		MOADEILKMGP.fillAmount = HKILCBIGPDC;
		if (Singleton<IPEDFCLPJCD>.Instance == null)
		{
			return;
		}
		bool active = Singleton<FMGKANMIAHD>.Instance.JGDEDKIMMOI(30u, out var _);
		OPMCAAFEACI.gameObject.SetActive(active);
		double num = Singleton<FMGKANMIAHD>.Instance.BIPOBBBCJGD();
		MJGHOBJHODN.text = ((Math.Abs(Math.Floor(num) - num) < double.Epsilon) ? string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260215), (int)num) : string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260215), num));
		DOTween.To((float IMBDBDFDNLH) =>
		{
			AKMOFPMJPGL.fillAmount = IMBDBDFDNLH;
			if (Mathf.Floor(IMBDBDFDNLH) != 0f)
			{
				CGBMGEDJEOK.HOJGFFBKCPA(1020073);
			}
		}, 0f, HKILCBIGPDC, 1f).SetAutoKill(autoKillOnCompletion: true).Play();
		DOTween.To((float IMBDBDFDNLH) =>
		{
			ALECGJNLLNK.text = "+" + Mathf.FloorToInt(IMBDBDFDNLH);
		}, ACCBLNKNKJM, 0f, 1f).SetAutoKill(autoKillOnCompletion: true).Play()
			.OnComplete(() =>
			{
				ALECGJNLLNK.gameObject.SetActive(value: false);
				OPMCAAFEACI.gameObject.SetActive(value: false);
			});
		Singleton<IPEDFCLPJCD>.Instance.PBMOJMDGKKI(Singleton<IPEDFCLPJCD>.Instance.CHKKFHNDLNA.JJDBINEHHEK, GCLAMIDCKEG, EGMJHKAAIDG);
		Singleton<IPEDFCLPJCD>.Instance.CNHABJBBFJI(Singleton<IPEDFCLPJCD>.Instance.CHKKFHNDLNA.JJDBINEHHEK, OCNNJIPGHLC);
	}

	public BHDHEPPOANN(Transform NMMILDIJDLE)
	{
		KMJIHGABOMM = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Settlement/SettlementPVPInfoItem.prefab").transform;
		KMJIHGABOMM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		CHGDHFKLIFB = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		JDDFHDLEILD = CHGDHFKLIFB.JOKJKBCBJAG("mSListChild_Content").transform;
		NFKIDPLLFGA = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_GrpEmpty").transform;
		GFKAKJMGIHB = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_RewardRoot").transform;
		MOADEILKMGP = CHGDHFKLIFB.JOKJKBCBJAG("mImg_Add") as Image;
		AKMOFPMJPGL = CHGDHFKLIFB.JOKJKBCBJAG("mImg_Now") as Image;
		ALECGJNLLNK = CHGDHFKLIFB.JOKJKBCBJAG("mText_Num") as Text;
		OCNNJIPGHLC = CHGDHFKLIFB.JOKJKBCBJAG("mImg_StarNum") as Image;
		IDBLPEJIIMM = CHGDHFKLIFB.JOKJKBCBJAG("mText_SocrelNum") as Text;
		GHLMMBBOHDM = CHGDHFKLIFB.JOKJKBCBJAG("mText_UP") as Text;
		GCLAMIDCKEG = CHGDHFKLIFB.JOKJKBCBJAG("mImg_Icon") as Image;
		EGMJHKAAIDG = CHGDHFKLIFB.JOKJKBCBJAG("mImg_IconBg") as Image;
		BAAIHNNPGNF = CHGDHFKLIFB.JOKJKBCBJAG("mText_GrpEmpty") as Text;
		OPMCAAFEACI = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_Up").transform;
		MJGHOBJHODN = CHGDHFKLIFB.JOKJKBCBJAG("mText_TextUp") as Text;
		Singleton<MessageSystemEx>.Instance.AddListener(1143u, JMBNKBDHCOI);
		BAAIHNNPGNF.text = HOMJKCMHFCE.OEFJKLGKDEC(120209);
	}

	public override void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB)
	{
		JPGMLHEAKBF CS_0024_003C_003E8__locals18 = new JPGMLHEAKBF();
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.pvpCmdData = Singleton<IPEDFCLPJCD>.Instance;
		if (CS_0024_003C_003E8__locals18.pvpCmdData != null)
		{
			JKDALJHGKOK jKDALJHGKOK = CS_0024_003C_003E8__locals18.pvpCmdData.DPBGBJIILHH(CS_0024_003C_003E8__locals18.pvpCmdData.CHKKFHNDLNA.JJDBINEHHEK);
			CS_0024_003C_003E8__locals18.lastPvpSeasonData = CS_0024_003C_003E8__locals18.pvpCmdData.DPBGBJIILHH(CS_0024_003C_003E8__locals18.pvpCmdData.AKKIFFODMBJ);
			ALECGJNLLNK.text = "+" + CS_0024_003C_003E8__locals18.pvpCmdData.ICIJDPMKLJG;
			IDBLPEJIIMM.text = HOMJKCMHFCE.OEFJKLGKDEC(120080) + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(112016), CS_0024_003C_003E8__locals18.pvpCmdData.LFDHJNNAENN, jKDALJHGKOK.IHNCFNKFHGH + 1);
			ALECGJNLLNK.gameObject.SetActive(CS_0024_003C_003E8__locals18.pvpCmdData.ICIJDPMKLJG != 0);
			CDNKGFIECBB = 1f * (float)(CS_0024_003C_003E8__locals18.pvpCmdData.NNJMLBBACBL - CS_0024_003C_003E8__locals18.lastPvpSeasonData.EAOPCOGOFCJ) / (float)(CS_0024_003C_003E8__locals18.lastPvpSeasonData.IHNCFNKFHGH - CS_0024_003C_003E8__locals18.lastPvpSeasonData.EAOPCOGOFCJ);
			CDNKGFIECBB = Mathf.Max(0f, CDNKGFIECBB);
			AKMOFPMJPGL.fillAmount = CDNKGFIECBB;
			HKILCBIGPDC = 1f * (float)(CS_0024_003C_003E8__locals18.pvpCmdData.LFDHJNNAENN - jKDALJHGKOK.EAOPCOGOFCJ) / (float)(jKDALJHGKOK.IHNCFNKFHGH - jKDALJHGKOK.EAOPCOGOFCJ);
			MOADEILKMGP.fillAmount = 1f * HKILCBIGPDC;
			if (CS_0024_003C_003E8__locals18.pvpCmdData.IIFCEJIKOHG)
			{
				MOADEILKMGP.fillAmount = 1f;
			}
			Singleton<IPEDFCLPJCD>.Instance.PBMOJMDGKKI(Singleton<IPEDFCLPJCD>.Instance.AKKIFFODMBJ, GCLAMIDCKEG, EGMJHKAAIDG);
			Singleton<IPEDFCLPJCD>.Instance.CNHABJBBFJI(Singleton<IPEDFCLPJCD>.Instance.AKKIFFODMBJ, OCNNJIPGHLC);
			DEPDHNIBCJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object o) =>
			{
				CS_0024_003C_003E8__locals18.MHBELALDCKF();
			});
			GHLMMBBOHDM.gameObject.SetActive(value: false);
		}
	}

	[CompilerGenerated]
	private void JMFKMOACMHF(float IMBDBDFDNLH)
	{
		AKMOFPMJPGL.fillAmount = IMBDBDFDNLH;
		if (Mathf.Floor(IMBDBDFDNLH) != 0f)
		{
			CGBMGEDJEOK.HOJGFFBKCPA(1020073);
		}
	}
}
