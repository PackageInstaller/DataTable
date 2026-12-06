using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using UnityEngine;

namespace UI.UIGizmos.Common.ComScreenItem;

public class ComScreenItemV2_PresetTeamTalent : ComScreenItemV2Talent
{
	[CompilerGenerated]
	private sealed class DECGOBGLNDD
	{
		public ComScreenItemV2_PresetTeamTalent _003C_003E4__this;

		public int maxSelection;

		internal int KBOJHCPEILO(PBABGDFGAPJ a, PBABGDFGAPJ b)
		{
			int num = _003C_003E4__this.DCNOMKFPOBK(a.HMGLJLNFOOC, a.KOKKEMABOMA, _003C_003E4__this.AJOLKBDEEKI);
			int value = _003C_003E4__this.DCNOMKFPOBK(b.HMGLJLNFOOC, b.KOKKEMABOMA, _003C_003E4__this.AJOLKBDEEKI);
			int num2 = num.CompareTo(value);
			if (num2 != 0)
			{
				return num2;
			}
			if (_003C_003E4__this.EFLFLEFCDOH > 0)
			{
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				foreach (KeyValuePair<DevelopProperty, IDLLBLBKAIL> item in _003C_003E4__this.NHHHPGAJJLP)
				{
					uint key = (uint)item.Key;
					int num7 = item.Value.HJOFBGLFPBO();
					int num8 = maxSelection - num7;
					if (a.ABJOPOGLIHG.ContainsKey(key))
					{
						num3 |= 1 << num8;
						num5++;
					}
					if (b.ABJOPOGLIHG.ContainsKey(key))
					{
						num4 |= 1 << num8;
						num6++;
					}
				}
				if (num5 != num6)
				{
					return num6.CompareTo(num5);
				}
				if (num3 != num4)
				{
					return num4.CompareTo(num3);
				}
			}
			bool value2 = Singleton<IPOOJMGOLIE>.Instance.KNGNKOBDJAK(_003C_003E4__this.AJOLKBDEEKI, a.KOKKEMABOMA);
			int num9 = Singleton<IPOOJMGOLIE>.Instance.KNGNKOBDJAK(_003C_003E4__this.AJOLKBDEEKI, b.KOKKEMABOMA).CompareTo(value2);
			if (num9 != 0)
			{
				return num9;
			}
			int value3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(a.KOKKEMABOMA).LLHOLOLDGHL;
			int num10 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(b.KOKKEMABOMA).LLHOLOLDGHL.CompareTo(value3);
			if (num10 != 0)
			{
				return num10;
			}
			bool value4 = Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(a.HMGLJLNFOOC);
			int num11 = Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(b.HMGLJLNFOOC).CompareTo(value4);
			if (num11 != 0)
			{
				return num11;
			}
			int num12 = b.KOKKEMABOMA.CompareTo(a.KOKKEMABOMA);
			if (num12 != 0)
			{
				return num12;
			}
			if (IPOOJMGOLIE.DGNFHLBIGKF())
			{
				bool value5 = Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE(a.HMGLJLNFOOC);
				int num13 = Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE(b.HMGLJLNFOOC).CompareTo(value5);
				if (num13 != 0)
				{
					return num13;
				}
			}
			return b.HMGLJLNFOOC.CompareTo(a.HMGLJLNFOOC);
		}

		public DECGOBGLNDD()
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

		internal int CGIEFOCBNNJ(PBABGDFGAPJ a, PBABGDFGAPJ b)
		{
			int num = _003C_003E4__this.DCNOMKFPOBK(a.HMGLJLNFOOC, a.KOKKEMABOMA, _003C_003E4__this.AJOLKBDEEKI);
			int value = _003C_003E4__this.DCNOMKFPOBK(b.HMGLJLNFOOC, b.KOKKEMABOMA, _003C_003E4__this.AJOLKBDEEKI);
			int num2 = num.CompareTo(value);
			if (num2 != 0)
			{
				return num2;
			}
			if (_003C_003E4__this.EFLFLEFCDOH > 0)
			{
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				foreach (KeyValuePair<DevelopProperty, IDLLBLBKAIL> item in _003C_003E4__this.NHHHPGAJJLP)
				{
					uint key = (uint)item.Key;
					int num7 = item.Value.HJOFBGLFPBO();
					int num8 = maxSelection - num7;
					if (a.ABJOPOGLIHG.ContainsKey(key))
					{
						num3 |= 1 << num8;
						num5++;
					}
					if (b.ABJOPOGLIHG.ContainsKey(key))
					{
						num4 |= 1 << num8;
						num6++;
					}
				}
				if (num5 != num6)
				{
					return num5.CompareTo(num6);
				}
				if (num3 != num4)
				{
					return num3.CompareTo(num4);
				}
			}
			bool flag = Singleton<IPOOJMGOLIE>.Instance.KNGNKOBDJAK(_003C_003E4__this.AJOLKBDEEKI, a.KOKKEMABOMA);
			bool value2 = Singleton<IPOOJMGOLIE>.Instance.KNGNKOBDJAK(_003C_003E4__this.AJOLKBDEEKI, b.KOKKEMABOMA);
			int num9 = flag.CompareTo(value2);
			if (num9 != 0)
			{
				return num9;
			}
			int num10 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(a.KOKKEMABOMA).LLHOLOLDGHL;
			int value3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(b.KOKKEMABOMA).LLHOLOLDGHL;
			int num11 = num10.CompareTo(value3);
			if (num11 != 0)
			{
				return num11;
			}
			bool flag2 = Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(a.HMGLJLNFOOC);
			bool value4 = Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(b.HMGLJLNFOOC);
			int num12 = flag2.CompareTo(value4);
			if (num12 != 0)
			{
				return num12;
			}
			int num13 = a.KOKKEMABOMA.CompareTo(b.KOKKEMABOMA);
			if (num13 != 0)
			{
				return num13;
			}
			if (IPOOJMGOLIE.DGNFHLBIGKF())
			{
				bool flag3 = Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE(a.HMGLJLNFOOC);
				bool value5 = Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE(b.HMGLJLNFOOC);
				int num14 = flag3.CompareTo(value5);
				if (num14 != 0)
				{
					return num14;
				}
			}
			return a.HMGLJLNFOOC.CompareTo(b.HMGLJLNFOOC);
		}
	}

	private NDHMMAOAIGH GHCHBAONKHD;

	private int JMGKLPDALDH = -1;

	protected override void KMOOBPALLEA(ref List<PBABGDFGAPJ> JPFCMHEDDEJ)
	{
		DECGOBGLNDD CS_0024_003C_003E8__locals20 = new DECGOBGLNDD();
		CS_0024_003C_003E8__locals20._003C_003E4__this = this;
		CS_0024_003C_003E8__locals20.maxSelection = (int)Singleton<IPOOJMGOLIE>.Instance.NDNACCHCJHJ();
		CELHBJLGKFN sortId;
		if (IsReverse)
		{
			sortId = (CELHBJLGKFN)SortId;
			if (sortId != CELHBJLGKFN.Rank)
			{
				return;
			}
			JPFCMHEDDEJ.Sort((PBABGDFGAPJ a, PBABGDFGAPJ b) =>
			{
				int num = CS_0024_003C_003E8__locals20._003C_003E4__this.DCNOMKFPOBK(a.HMGLJLNFOOC, a.KOKKEMABOMA, CS_0024_003C_003E8__locals20._003C_003E4__this.AJOLKBDEEKI);
				int value = CS_0024_003C_003E8__locals20._003C_003E4__this.DCNOMKFPOBK(b.HMGLJLNFOOC, b.KOKKEMABOMA, CS_0024_003C_003E8__locals20._003C_003E4__this.AJOLKBDEEKI);
				int num2 = num.CompareTo(value);
				if (num2 != 0)
				{
					return num2;
				}
				if (CS_0024_003C_003E8__locals20._003C_003E4__this.EFLFLEFCDOH > 0)
				{
					int num3 = 0;
					int num4 = 0;
					int num5 = 0;
					int num6 = 0;
					foreach (KeyValuePair<DevelopProperty, IDLLBLBKAIL> item in CS_0024_003C_003E8__locals20._003C_003E4__this.NHHHPGAJJLP)
					{
						uint key = (uint)item.Key;
						int num7 = item.Value.HJOFBGLFPBO();
						int num8 = CS_0024_003C_003E8__locals20.maxSelection - num7;
						if (a.ABJOPOGLIHG.ContainsKey(key))
						{
							num3 |= 1 << num8;
							num5++;
						}
						if (b.ABJOPOGLIHG.ContainsKey(key))
						{
							num4 |= 1 << num8;
							num6++;
						}
					}
					if (num5 != num6)
					{
						return num5.CompareTo(num6);
					}
					if (num3 != num4)
					{
						return num3.CompareTo(num4);
					}
				}
				bool flag = Singleton<IPOOJMGOLIE>.Instance.KNGNKOBDJAK(CS_0024_003C_003E8__locals20._003C_003E4__this.AJOLKBDEEKI, a.KOKKEMABOMA);
				bool value2 = Singleton<IPOOJMGOLIE>.Instance.KNGNKOBDJAK(CS_0024_003C_003E8__locals20._003C_003E4__this.AJOLKBDEEKI, b.KOKKEMABOMA);
				int num9 = flag.CompareTo(value2);
				if (num9 != 0)
				{
					return num9;
				}
				int num10 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(a.KOKKEMABOMA).LLHOLOLDGHL;
				int value3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(b.KOKKEMABOMA).LLHOLOLDGHL;
				int num11 = num10.CompareTo(value3);
				if (num11 != 0)
				{
					return num11;
				}
				bool flag2 = Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(a.HMGLJLNFOOC);
				bool value4 = Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(b.HMGLJLNFOOC);
				int num12 = flag2.CompareTo(value4);
				if (num12 != 0)
				{
					return num12;
				}
				int num13 = a.KOKKEMABOMA.CompareTo(b.KOKKEMABOMA);
				if (num13 != 0)
				{
					return num13;
				}
				if (IPOOJMGOLIE.DGNFHLBIGKF())
				{
					bool flag3 = Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE(a.HMGLJLNFOOC);
					bool value5 = Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE(b.HMGLJLNFOOC);
					int num14 = flag3.CompareTo(value5);
					if (num14 != 0)
					{
						return num14;
					}
				}
				return a.HMGLJLNFOOC.CompareTo(b.HMGLJLNFOOC);
			});
			return;
		}
		sortId = (CELHBJLGKFN)SortId;
		if (sortId != CELHBJLGKFN.Rank)
		{
			return;
		}
		JPFCMHEDDEJ.Sort((PBABGDFGAPJ a, PBABGDFGAPJ b) =>
		{
			int num = CS_0024_003C_003E8__locals20._003C_003E4__this.DCNOMKFPOBK(a.HMGLJLNFOOC, a.KOKKEMABOMA, CS_0024_003C_003E8__locals20._003C_003E4__this.AJOLKBDEEKI);
			int value = CS_0024_003C_003E8__locals20._003C_003E4__this.DCNOMKFPOBK(b.HMGLJLNFOOC, b.KOKKEMABOMA, CS_0024_003C_003E8__locals20._003C_003E4__this.AJOLKBDEEKI);
			int num2 = num.CompareTo(value);
			if (num2 != 0)
			{
				return num2;
			}
			if (CS_0024_003C_003E8__locals20._003C_003E4__this.EFLFLEFCDOH > 0)
			{
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				foreach (KeyValuePair<DevelopProperty, IDLLBLBKAIL> item2 in CS_0024_003C_003E8__locals20._003C_003E4__this.NHHHPGAJJLP)
				{
					uint key = (uint)item2.Key;
					int num7 = item2.Value.HJOFBGLFPBO();
					int num8 = CS_0024_003C_003E8__locals20.maxSelection - num7;
					if (a.ABJOPOGLIHG.ContainsKey(key))
					{
						num3 |= 1 << num8;
						num5++;
					}
					if (b.ABJOPOGLIHG.ContainsKey(key))
					{
						num4 |= 1 << num8;
						num6++;
					}
				}
				if (num5 != num6)
				{
					return num6.CompareTo(num5);
				}
				if (num3 != num4)
				{
					return num4.CompareTo(num3);
				}
			}
			bool value2 = Singleton<IPOOJMGOLIE>.Instance.KNGNKOBDJAK(CS_0024_003C_003E8__locals20._003C_003E4__this.AJOLKBDEEKI, a.KOKKEMABOMA);
			int num9 = Singleton<IPOOJMGOLIE>.Instance.KNGNKOBDJAK(CS_0024_003C_003E8__locals20._003C_003E4__this.AJOLKBDEEKI, b.KOKKEMABOMA).CompareTo(value2);
			if (num9 != 0)
			{
				return num9;
			}
			int value3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(a.KOKKEMABOMA).LLHOLOLDGHL;
			int num10 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(b.KOKKEMABOMA).LLHOLOLDGHL.CompareTo(value3);
			if (num10 != 0)
			{
				return num10;
			}
			bool value4 = Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(a.HMGLJLNFOOC);
			int num11 = Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(b.HMGLJLNFOOC).CompareTo(value4);
			if (num11 != 0)
			{
				return num11;
			}
			int num12 = b.KOKKEMABOMA.CompareTo(a.KOKKEMABOMA);
			if (num12 != 0)
			{
				return num12;
			}
			if (IPOOJMGOLIE.DGNFHLBIGKF())
			{
				bool value5 = Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE(a.HMGLJLNFOOC);
				int num13 = Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE(b.HMGLJLNFOOC).CompareTo(value5);
				if (num13 != 0)
				{
					return num13;
				}
			}
			return b.HMGLJLNFOOC.CompareTo(a.HMGLJLNFOOC);
		});
	}

	public void KBHHDGHNGLE(KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA, int NDELDIDFIFC = -1)
	{
		HFAKLOGEFPC = EPCAPMFKLCA;
		JMGKLPDALDH = NDELDIDFIFC;
	}

	private int DCNOMKFPOBK(ulong FJLPDJOIEAI, uint KOKKEMABOMA, uint GLMHFKJLMDP)
	{
		int result = 100;
		if (GHCHBAONKHD == null || GLMHFKJLMDP == 0)
		{
			return result;
		}
		NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(KOKKEMABOMA);
		if (dataById == null)
		{
			return result;
		}
		JABKANNGELA jABKANNGELA = GHCHBAONKHD.DEHPDKDDMCN(GLMHFKJLMDP);
		switch ((JALGLMNONBI)dataById.KJIHEGPIOPH)
		{
		case JALGLMNONBI.Private:
		{
			for (int l = 0; l < jABKANNGELA.FEMLALMNGBI.Count; l++)
			{
				if (jABKANNGELA.FEMLALMNGBI.get_Item(l) == KOKKEMABOMA)
				{
					return l;
				}
			}
			break;
		}
		case JALGLMNONBI.Public:
		{
			for (int j = 0; j < jABKANNGELA.CPODEKNMDLN.Count; j++)
			{
				if (jABKANNGELA.CPODEKNMDLN.get_Item(j) == FJLPDJOIEAI)
				{
					return j;
				}
			}
			break;
		}
		case JALGLMNONBI.Sp:
		{
			for (int k = 0; k < jABKANNGELA.KJBPEPEKGFL.Count; k++)
			{
				if (jABKANNGELA.KJBPEPEKGFL.get_Item(k) == KOKKEMABOMA)
				{
					return k;
				}
			}
			break;
		}
		case JALGLMNONBI.Love:
		{
			for (int i = 0; i < jABKANNGELA.FNHBKLEJJNA.Count; i++)
			{
				if (jABKANNGELA.FNHBKLEJJNA.get_Item(i) == FJLPDJOIEAI)
				{
					return i;
				}
			}
			break;
		}
		}
		return result;
	}

	public void NCBDLEMGEON(NDHMMAOAIGH MCMOABFFIMA, uint GLMHFKJLMDP, bool KGNPOCOAKME)
	{
		GHCHBAONKHD = MCMOABFFIMA;
		EOGJCKMBCNF(GLMHFKJLMDP, KGNPOCOAKME);
	}

	public override void DBPNAMHGCBM()
	{
		MNMNCPBAPGI.Clear();
		if (!IBLICCPGFPI)
		{
			return;
		}
		JABKANNGELA jABKANNGELA = GHCHBAONKHD.DEHPDKDDMCN(AJOLKBDEEKI);
		if (jABKANNGELA?.CPODEKNMDLN == null)
		{
			return;
		}
		foreach (ulong item in jABKANNGELA.CPODEKNMDLN)
		{
			int i = 0;
			int count;
			for (count = KKBPEHGNKJM.Count; i < count && KKBPEHGNKJM.get_Item(i).HMGLJLNFOOC != item; i++)
			{
			}
			if (i < count)
			{
				KKBPEHGNKJM.RemoveAt(i);
			}
			PBABGDFGAPJ pBABGDFGAPJ = Singleton<IPOOJMGOLIE>.Instance.HDMNIKBALDO(item);
			if (pBABGDFGAPJ != null && pBABGDFGAPJ.GBPEAPADEMG?.KJIHEGPIOPH == 2)
			{
				MNMNCPBAPGI.Add(pBABGDFGAPJ);
			}
		}
	}

	private void DMKAMNDPLON()
	{
		if (JMGKLPDALDH != -1)
		{
			Canvas component = CEONKPCCCBO.EEICGDNBCHC.GetComponent<Canvas>();
			if ((bool)component)
			{
				component.sortingOrder = JMGKLPDALDH;
			}
		}
	}

	public override void HDEPLPCJLMC()
	{
		base.HDEPLPCJLMC();
		DMKAMNDPLON();
	}

	protected override bool ODCEMCLPKKG(PBABGDFGAPJ DMLAAAJAFLL)
	{
		if (GHCHBAONKHD != null)
		{
			GHCHBAONKHD.PMMEIIOEJNC(DMLAAAJAFLL.HMGLJLNFOOC, out var GLMHFKJLMDP);
			GHCHBAONKHD.NALLPABDDOL(DMLAAAJAFLL.HMGLJLNFOOC, out var GLMHFKJLMDP2);
			int iMBDBDFDNLH = ((GLMHFKJLMDP != 0 || GLMHFKJLMDP2 != 0) ? 1 : 2);
			return CEONKPCCCBO.ENAIADAGBCM(2, iMBDBDFDNLH);
		}
		return false;
	}
}
