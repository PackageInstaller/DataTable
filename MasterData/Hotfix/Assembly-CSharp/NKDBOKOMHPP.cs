using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NKDBOKOMHPP
{
	[CompilerGenerated]
	private sealed class LNPOKMOHPJO
	{
		public NKDBOKOMHPP _003C_003E4__this;

		public int targetValue;

		public (int level, bool limitMaxLv, bool maxLv, int lvExp, int lvUpExp) curLevelInfo;

		public bool levelUp;

		public int exp;

		public DOGetter<float> _003C_003E9__1;

		public DOSetter<float> _003C_003E9__2;

		public DOGetter<float> _003C_003E9__4;

		public DOSetter<float> _003C_003E9__5;

		public TweenCallback _003C_003E9__3;

		internal unsafe float JNNPGBALHBI()
		{
			//IL_0004: Invalid comparison between Unknown and I
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)checked((nuint)/*Error near IL_0004: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (*(long*)(nint)/*Error near IL_0007: Stack underflow*/ <= 7)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_000c: Stack underflow*/- /*Error near IL_000c: Stack underflow*/;
			/*Error near IL_000c: Metadata token must be either a methoddef, memberref or methodspec*/;
		}

		internal unsafe void GICFBKOGFKO(float x)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: stloc 1 (out-of-bounds)*/;
			if (/*Error near IL_0006: Stack underflow*/ != checked(/*Error near IL_0004: Stack underflow*/ + /*Error near IL_0004: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(IntPtr*)(nint)/*Error near IL_0007: Stack underflow*/;
			_ = 8;
			/*Error near IL_0008: Invalid metadata token for ldtoken instruction.*/;
		}

		internal unsafe void KHNMKOACEFP(float x)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: stloc 1 (out-of-bounds)*/;
			if (/*Error near IL_0006: Stack underflow*/ != checked(/*Error near IL_0004: Stack underflow*/ + /*Error near IL_0004: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(IntPtr*)(nint)/*Error near IL_0007: Stack underflow*/;
			_ = 8;
			/*Error near IL_0008: Invalid metadata token for ldtoken instruction.*/;
		}

		public LNPOKMOHPJO()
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

		internal unsafe void DAIGCHPPCHA()
		{
			_003C_003E4__this.CDBHKKHCOCF.KJKHOEOBEPE(curLevelInfo.limitMaxLv);
			if (!levelUp)
			{
				return;
			}
			_003C_003E4__this.EIDJPJBIIHA(ECACABAAFDJ: true);
			_003C_003E4__this.IMLHLFFHMHF.SetTrigger("Lvup");
			_003C_003E4__this.POOHDDMMMLJ.KJKHOEOBEPE(curLevelInfo.maxLv);
			if (curLevelInfo.maxLv)
			{
				_003C_003E4__this.ACGLEOGCEBB.KJKHOEOBEPE(JLDANEKNAAH: false);
				return;
			}
			_003C_003E4__this.DOAOAFKDAEK.minValue = 0f;
			_003C_003E4__this.DOAOAFKDAEK.maxValue = curLevelInfo.lvUpExp;
			_003C_003E4__this.DOAOAFKDAEK.value = 0f;
			_003C_003E4__this.BGBCLNLGLCN.minValue = 0f;
			_003C_003E4__this.BGBCLNLGLCN.maxValue = curLevelInfo.lvUpExp;
			_003C_003E4__this.BGBCLNLGLCN.value = curLevelInfo.lvExp;
			_003C_003E4__this.FEFCMDCNIAL(curLevelInfo.lvExp, curLevelInfo.lvUpExp, exp);
			_003C_003E4__this.BNCJEEBOBFK = DOTween.To(() =>
			{
				//IL_0004: Invalid comparison between Unknown and I
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)checked((nuint)/*Error near IL_0004: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (*(long*)(nint)/*Error near IL_0007: Stack underflow*/ <= 7)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_000c: Stack underflow*/- /*Error near IL_000c: Stack underflow*/;
				/*Error near IL_000c: Metadata token must be either a methoddef, memberref or methodspec*/;
			}, (float x) =>
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 1 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ != checked(/*Error near IL_0004: Stack underflow*/ + /*Error near IL_0004: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(IntPtr*)(nint)/*Error near IL_0007: Stack underflow*/;
				_ = 8;
				/*Error near IL_0008: Invalid metadata token for ldtoken instruction.*/;
			}, curLevelInfo.lvExp, 1f).SetEase(Ease.OutQuad);
		}

		internal unsafe void ONHGCNACDIA(object obj)
		{
			_003C_003E4__this.BNCJEEBOBFK = DOTween.To(() =>
			{
				//IL_0004: Invalid comparison between Unknown and I
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)checked((nuint)/*Error near IL_0004: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (*(long*)(nint)/*Error near IL_0007: Stack underflow*/ <= 7)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_000c: Stack underflow*/- /*Error near IL_000c: Stack underflow*/;
				/*Error near IL_000c: Metadata token must be either a methoddef, memberref or methodspec*/;
			}, (float x) =>
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 1 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ != checked(/*Error near IL_0004: Stack underflow*/ + /*Error near IL_0004: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(IntPtr*)(nint)/*Error near IL_0007: Stack underflow*/;
				_ = 8;
				/*Error near IL_0008: Invalid metadata token for ldtoken instruction.*/;
			}, targetValue, 1f).SetEase(Ease.OutQuad).OnComplete(() =>
			{
				_003C_003E4__this.CDBHKKHCOCF.KJKHOEOBEPE(curLevelInfo.limitMaxLv);
				if (levelUp)
				{
					_003C_003E4__this.EIDJPJBIIHA(ECACABAAFDJ: true);
					_003C_003E4__this.IMLHLFFHMHF.SetTrigger("Lvup");
					_003C_003E4__this.POOHDDMMMLJ.KJKHOEOBEPE(curLevelInfo.maxLv);
					if (curLevelInfo.maxLv)
					{
						_003C_003E4__this.ACGLEOGCEBB.KJKHOEOBEPE(JLDANEKNAAH: false);
					}
					else
					{
						_003C_003E4__this.DOAOAFKDAEK.minValue = 0f;
						_003C_003E4__this.DOAOAFKDAEK.maxValue = curLevelInfo.lvUpExp;
						_003C_003E4__this.DOAOAFKDAEK.value = 0f;
						_003C_003E4__this.BGBCLNLGLCN.minValue = 0f;
						_003C_003E4__this.BGBCLNLGLCN.maxValue = curLevelInfo.lvUpExp;
						_003C_003E4__this.BGBCLNLGLCN.value = curLevelInfo.lvExp;
						_003C_003E4__this.FEFCMDCNIAL(curLevelInfo.lvExp, curLevelInfo.lvUpExp, exp);
						_003C_003E4__this.BNCJEEBOBFK = DOTween.To(() =>
						{
							//IL_0004: Invalid comparison between Unknown and I
							//IL_000b: Unknown result type (might be due to invalid IL or missing references)
							if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)checked((nuint)/*Error near IL_0004: Stack underflow*/))
							{
								/*Error: Invalid branch target*/;
							}
							if (*(long*)(nint)/*Error near IL_0007: Stack underflow*/ <= 7)
							{
								/*Error: Invalid branch target*/;
							}
							_ = /*Error near IL_000c: Stack underflow*/- /*Error near IL_000c: Stack underflow*/;
							/*Error near IL_000c: Metadata token must be either a methoddef, memberref or methodspec*/;
						}, (float x) =>
						{
							//IL_0003: Unknown result type (might be due to invalid IL or missing references)
							if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0002: stloc 1 (out-of-bounds)*/;
							if (/*Error near IL_0006: Stack underflow*/ != checked(/*Error near IL_0004: Stack underflow*/ + /*Error near IL_0004: Stack underflow*/))
							{
								/*Error: Invalid branch target*/;
							}
							_ = *(IntPtr*)(nint)/*Error near IL_0007: Stack underflow*/;
							_ = 8;
							/*Error near IL_0008: Invalid metadata token for ldtoken instruction.*/;
						}, curLevelInfo.lvExp, 1f).SetEase(Ease.OutQuad);
					}
				}
			});
		}

		internal unsafe float MMLIKNGMLLO()
		{
			//IL_0004: Invalid comparison between Unknown and I
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)checked((nuint)/*Error near IL_0004: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (*(long*)(nint)/*Error near IL_0007: Stack underflow*/ <= 7)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_000c: Stack underflow*/- /*Error near IL_000c: Stack underflow*/;
			/*Error near IL_000c: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
	}

	private Tweener BNCJEEBOBFK;

	private AJKNCHEJGEA JKEFHBIJIAN;

	private APDLGFBNGBI.KNNDFOAOGCB AHANLOEHHAM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private LuaBindingNew AEAJIGDBOEC;

	private LuaBindingNew KEIJADGPJBF;

	private Text GAPBBEOBNKF;

	private Animator IMLHLFFHMHF;

	private RectTransform LDGNJDGPPJD;

	private Text EJFFECAHOBO;

	private Text ACGLEOGCEBB;

	private RectTransform POOHDDMMMLJ;

	private Slider BGBCLNLGLCN;

	private Slider DOAOAFKDAEK;

	private RectTransform NMOFPFODCGB;

	private Text BIDPDMEKLCL;

	private ScrollListChild FIADCHLCLKP;

	private RectTransform FADLIAOMDFA;

	private ScrollListChild HEFGKAIOBFL;

	private LuaBindingNew ADMKBGGJJNH;

	private RectTransform CDBHKKHCOCF;

	public NKDBOKOMHPP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (ADMKBGGJJNH.DEEGNNPPAOH<GFButton>("mBtn_Share", out var LFMBGFBHEBI))
		{
			AGAKLCLLJEN.IBMAIAPBOFM(LFMBGFBHEBI, LADJJBPMKHH);
		}
	}

	public void MHEEICBDOEE()
	{
		if (ADMKBGGJJNH.DEEGNNPPAOH<GFButton>("mBtn_Share", out var LFMBGFBHEBI))
		{
			AGAKLCLLJEN.IHDPIKDLLLP(LFMBGFBHEBI, LADJJBPMKHH);
		}
		JKEFHBIJIAN?.CMDIPCEEPHO();
		BNCJEEBOBFK?.Kill();
		FIADCHLCLKP.PNIJEOPHBEE();
		HEFGKAIOBFL.PNIJEOPHBEE();
	}

	public void MFJKODOFINF()
	{
		ADMKBGGJJNH.KJKHOEOBEPE(JLDANEKNAAH: false);
		AEAJIGDBOEC.KJKHOEOBEPE(JLDANEKNAAH: false);
		KEIJADGPJBF.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (KEIJADGPJBF.DEEGNNPPAOH<Text>("mText_Title", out var LFMBGFBHEBI))
		{
			LFMBGFBHEBI.text = HOMJKCMHFCE.OEFJKLGKDEC(2025049);
		}
		if (KEIJADGPJBF.DEEGNNPPAOH<Text>("mText_Des", out var LFMBGFBHEBI2))
		{
			LFMBGFBHEBI2.text = HOMJKCMHFCE.OEFJKLGKDEC(2025050);
		}
	}

	private void FEFCMDCNIAL(int ODLGJBEFNKN, int HIDMHKCBMGC, int AONJIOIEOGI)
	{
		ACGLEOGCEBB.text = $"{ODLGJBEFNKN}/{HIDMHKCBMGC} <color=\"#ff5d37\">+{AONJIOIEOGI}</color>";
	}

	public unsafe void AMBDFHAIBCE((int level, bool limitMaxLv, bool maxLv, int lvExp, int lvUpExp) KLCCHLNKBHJ, (int level, bool limitMaxLv, bool maxLv, int lvExp, int lvUpExp) FJGPLDDPLOK, int GOLBJICPKEE)
	{
		LNPOKMOHPJO CS_0024_003C_003E8__locals40 = new LNPOKMOHPJO();
		CS_0024_003C_003E8__locals40._003C_003E4__this = this;
		CS_0024_003C_003E8__locals40.curLevelInfo = FJGPLDDPLOK;
		CS_0024_003C_003E8__locals40.exp = GOLBJICPKEE;
		if (KLCCHLNKBHJ.maxLv)
		{
			DOAOAFKDAEK.minValue = 0f;
			DOAOAFKDAEK.maxValue = KLCCHLNKBHJ.lvUpExp;
			DOAOAFKDAEK.value = KLCCHLNKBHJ.lvExp;
			BGBCLNLGLCN.minValue = 0f;
			BGBCLNLGLCN.maxValue = KLCCHLNKBHJ.lvUpExp;
			BGBCLNLGLCN.value = KLCCHLNKBHJ.lvExp;
			ACGLEOGCEBB.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		DOAOAFKDAEK.minValue = 0f;
		DOAOAFKDAEK.maxValue = KLCCHLNKBHJ.lvUpExp;
		DOAOAFKDAEK.value = KLCCHLNKBHJ.lvExp;
		BGBCLNLGLCN.minValue = 0f;
		BGBCLNLGLCN.maxValue = KLCCHLNKBHJ.lvUpExp;
		CS_0024_003C_003E8__locals40.levelUp = CS_0024_003C_003E8__locals40.curLevelInfo.level > KLCCHLNKBHJ.level;
		CS_0024_003C_003E8__locals40.targetValue = 0;
		if (CS_0024_003C_003E8__locals40.levelUp)
		{
			CS_0024_003C_003E8__locals40.targetValue = KLCCHLNKBHJ.lvUpExp;
		}
		else
		{
			CS_0024_003C_003E8__locals40.targetValue = CS_0024_003C_003E8__locals40.curLevelInfo.lvExp;
		}
		BGBCLNLGLCN.value = CS_0024_003C_003E8__locals40.targetValue;
		FEFCMDCNIAL(CS_0024_003C_003E8__locals40.targetValue, KLCCHLNKBHJ.lvUpExp, CS_0024_003C_003E8__locals40.exp);
		if (CS_0024_003C_003E8__locals40.exp == 0)
		{
			return;
		}
		JKEFHBIJIAN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.36f, (object obj) =>
		{
			CS_0024_003C_003E8__locals40._003C_003E4__this.BNCJEEBOBFK = DOTween.To(() =>
			{
				//IL_0004: Invalid comparison between Unknown and I
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)checked((nuint)/*Error near IL_0004: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (*(long*)(nint)/*Error near IL_0007: Stack underflow*/ <= 7)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_000c: Stack underflow*/- /*Error near IL_000c: Stack underflow*/;
				/*Error near IL_000c: Metadata token must be either a methoddef, memberref or methodspec*/;
			}, (float x) =>
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 1 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ != checked(/*Error near IL_0004: Stack underflow*/ + /*Error near IL_0004: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(IntPtr*)(nint)/*Error near IL_0007: Stack underflow*/;
				_ = 8;
				/*Error near IL_0008: Invalid metadata token for ldtoken instruction.*/;
			}, CS_0024_003C_003E8__locals40.targetValue, 1f).SetEase(Ease.OutQuad).OnComplete(() =>
			{
				CS_0024_003C_003E8__locals40._003C_003E4__this.CDBHKKHCOCF.KJKHOEOBEPE(CS_0024_003C_003E8__locals40.curLevelInfo.limitMaxLv);
				if (CS_0024_003C_003E8__locals40.levelUp)
				{
					CS_0024_003C_003E8__locals40._003C_003E4__this.EIDJPJBIIHA(ECACABAAFDJ: true);
					CS_0024_003C_003E8__locals40._003C_003E4__this.IMLHLFFHMHF.SetTrigger("Lvup");
					CS_0024_003C_003E8__locals40._003C_003E4__this.POOHDDMMMLJ.KJKHOEOBEPE(CS_0024_003C_003E8__locals40.curLevelInfo.maxLv);
					if (CS_0024_003C_003E8__locals40.curLevelInfo.maxLv)
					{
						CS_0024_003C_003E8__locals40._003C_003E4__this.ACGLEOGCEBB.KJKHOEOBEPE(JLDANEKNAAH: false);
					}
					else
					{
						CS_0024_003C_003E8__locals40._003C_003E4__this.DOAOAFKDAEK.minValue = 0f;
						CS_0024_003C_003E8__locals40._003C_003E4__this.DOAOAFKDAEK.maxValue = CS_0024_003C_003E8__locals40.curLevelInfo.lvUpExp;
						CS_0024_003C_003E8__locals40._003C_003E4__this.DOAOAFKDAEK.value = 0f;
						CS_0024_003C_003E8__locals40._003C_003E4__this.BGBCLNLGLCN.minValue = 0f;
						CS_0024_003C_003E8__locals40._003C_003E4__this.BGBCLNLGLCN.maxValue = CS_0024_003C_003E8__locals40.curLevelInfo.lvUpExp;
						CS_0024_003C_003E8__locals40._003C_003E4__this.BGBCLNLGLCN.value = CS_0024_003C_003E8__locals40.curLevelInfo.lvExp;
						CS_0024_003C_003E8__locals40._003C_003E4__this.FEFCMDCNIAL(CS_0024_003C_003E8__locals40.curLevelInfo.lvExp, CS_0024_003C_003E8__locals40.curLevelInfo.lvUpExp, CS_0024_003C_003E8__locals40.exp);
						CS_0024_003C_003E8__locals40._003C_003E4__this.BNCJEEBOBFK = DOTween.To(() =>
						{
							//IL_0004: Invalid comparison between Unknown and I
							//IL_000b: Unknown result type (might be due to invalid IL or missing references)
							if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)checked((nuint)/*Error near IL_0004: Stack underflow*/))
							{
								/*Error: Invalid branch target*/;
							}
							if (*(long*)(nint)/*Error near IL_0007: Stack underflow*/ <= 7)
							{
								/*Error: Invalid branch target*/;
							}
							_ = /*Error near IL_000c: Stack underflow*/- /*Error near IL_000c: Stack underflow*/;
							/*Error near IL_000c: Metadata token must be either a methoddef, memberref or methodspec*/;
						}, (float x) =>
						{
							//IL_0003: Unknown result type (might be due to invalid IL or missing references)
							if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0002: stloc 1 (out-of-bounds)*/;
							if (/*Error near IL_0006: Stack underflow*/ != checked(/*Error near IL_0004: Stack underflow*/ + /*Error near IL_0004: Stack underflow*/))
							{
								/*Error: Invalid branch target*/;
							}
							_ = *(IntPtr*)(nint)/*Error near IL_0007: Stack underflow*/;
							_ = 8;
							/*Error near IL_0008: Invalid metadata token for ldtoken instruction.*/;
						}, CS_0024_003C_003E8__locals40.curLevelInfo.lvExp, 1f).SetEase(Ease.OutQuad);
					}
				}
			});
		});
	}

	public void PBDPJEKKMCN(APDLGFBNGBI.KNNDFOAOGCB AHANLOEHHAM)
	{
		this.AHANLOEHHAM = AHANLOEHHAM;
		uint hIKIEDMENJB = AHANLOEHHAM.HIKIEDMENJB;
		uint mPGPMDEKPFN = AHANLOEHHAM.MPGPMDEKPFN;
		uint fJGEBJEBPJG = AHANLOEHHAM.FJGEBJEBPJG;
		ADMKBGGJJNH.KJKHOEOBEPE(JLDANEKNAAH: true);
		AEAJIGDBOEC.KJKHOEOBEPE(JLDANEKNAAH: true);
		KEIJADGPJBF.KJKHOEOBEPE(JLDANEKNAAH: false);
		ILFGMIDOFMI dataById = LKPKEOCIFAI.CLDMPGPPDGO.GetDataById(hIKIEDMENJB);
		if (AEAJIGDBOEC.DEEGNNPPAOH<Image>("mImg_Rated", out var LFMBGFBHEBI))
		{
			Sprite sprite = APCFNMEIDEM.CJNGONEAOEM("End", dataById?.HJANMMINPGN);
			LFMBGFBHEBI.sprite = sprite;
		}
		if (AEAJIGDBOEC.DEEGNNPPAOH<Text>("mText_Title", out var LFMBGFBHEBI2))
		{
			LFMBGFBHEBI2.text = dataById?.JJOBIFGBEMI.EFBNCCHMFCE;
		}
		if (AEAJIGDBOEC.DEEGNNPPAOH<Text>("mText_Num", out var LFMBGFBHEBI3))
		{
			LFMBGFBHEBI3.text = mPGPMDEKPFN.ToString();
		}
		if (AEAJIGDBOEC.DEEGNNPPAOH<Text>("mText_Time", out var LFMBGFBHEBI4))
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(fJGEBJEBPJG);
			if (timeSpan.Hours > 0)
			{
				LFMBGFBHEBI4.text = timeSpan.ToString("hh\\:mm\\:ss");
			}
			else
			{
				LFMBGFBHEBI4.text = timeSpan.ToString("mm\\:ss");
			}
		}
		FJFODENCHCM(AHANLOEHHAM.OJFHACJPLFB, AHANLOEHHAM.CNIOEGCCLPJ);
	}

	public void BPDNOCHHGAC(int JJDBINEHHEK, bool FBJDFEJJGIB, bool BLHNPLACNOI)
	{
		GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2004015), JJDBINEHHEK);
		POOHDDMMMLJ.KJKHOEOBEPE(FBJDFEJJGIB);
		CDBHKKHCOCF.KJKHOEOBEPE(BLHNPLACNOI);
	}

	public void MLOAMGLJKDB(int JJDBINEHHEK)
	{
		EJFFECAHOBO.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2004015), JJDBINEHHEK);
	}

	public void AOKKALNKEJI(uint GLMHFKJLMDP, uint GMLINCINJON, uint PHBNMLDOHAM)
	{
		LuaBindingNew component = FIADCHLCLKP.JBJILGPFMHJ().GetComponent<LuaBindingNew>();
		if (component.DEEGNNPPAOH<Text>("mText_Name", out var LFMBGFBHEBI))
		{
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
			LFMBGFBHEBI.text = dataById?.LOFOELMBDBM.EFBNCCHMFCE ?? string.Empty;
		}
		if (component.DEEGNNPPAOH<Text>("mText_OldLevel", out var LFMBGFBHEBI2))
		{
			LFMBGFBHEBI2.text = $"{GMLINCINJON}";
		}
		if (component.DEEGNNPPAOH<Text>("mText_NewLevel", out var LFMBGFBHEBI3))
		{
			LFMBGFBHEBI3.text = $"{PHBNMLDOHAM}";
		}
	}

	public void OHJGIEDKEME(int ENILHNDNLFG)
	{
		BIDPDMEKLCL.IADCEMBKBHK($"+{ENILHNDNLFG}");
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AEAJIGDBOEC = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_Success");
		KEIJADGPJBF = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_Stop");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		IMLHLFFHMHF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Lv");
		LDGNJDGPPJD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LvNew");
		EJFFECAHOBO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvNew");
		ACGLEOGCEBB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Exp");
		POOHDDMMMLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LvMax");
		BGBCLNLGLCN = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_Increase");
		DOAOAFKDAEK = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_Normal");
		NMOFPFODCGB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TeamExp");
		BIDPDMEKLCL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TeamExpAdd");
		FIADCHLCLKP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Gun");
		FADLIAOMDFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward");
		HEFGKAIOBFL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Reward");
		ADMKBGGJJNH = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_Share");
		CDBHKKHCOCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LvLimit");
	}

	public void JHHHKOENFAM(List<(int id, int num)> FJCKKPPFOEF)
	{
		if (FJCKKPPFOEF == null || FJCKKPPFOEF.Count == 0)
		{
			FADLIAOMDFA.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		FADLIAOMDFA.KJKHOEOBEPE(JLDANEKNAAH: true);
		foreach (var item in FJCKKPPFOEF)
		{
			LKBDNFLEOMD lKBDNFLEOMD = new LKBDNFLEOMD(HEFGKAIOBFL.JBJILGPFMHJ());
			var (kOKKEMABOMA, iNBEPFFJIJG) = item;
			lKBDNFLEOMD.AGBIEHDPONB(new HIHIFAFGBPG((uint)kOKKEMABOMA, iNBEPFFJIJG, 0L, -1, 0, 0, 0, 0, 0, 0, MDGMOALONOI: false, 0u, 0uL), null);
		}
	}

	public void FJFODENCHCM(bool IGCPKCFAHDA, uint INBEPFFJIJG)
	{
		if (ADMKBGGJJNH.DEEGNNPPAOH<RectTransform>("mTrans_ShareReward", out var LFMBGFBHEBI))
		{
			LFMBGFBHEBI.KJKHOEOBEPE(!IGCPKCFAHDA);
		}
		if (ADMKBGGJJNH.DEEGNNPPAOH<Text>("mText_Num", out var LFMBGFBHEBI2))
		{
			LFMBGFBHEBI2.text = $"x{INBEPFFJIJG}";
		}
	}

	private void LADJJBPMKHH()
	{
		if (AHANLOEHHAM != null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESSettlementEndSharePanel, AHANLOEHHAM);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void EIDJPJBIIHA(bool ECACABAAFDJ)
	{
		LDGNJDGPPJD.KJKHOEOBEPE(ECACABAAFDJ);
	}
}
