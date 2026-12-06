using System;
using System.Collections.Generic;
using IWanna;
using UnityEngine;

public sealed class IMKFCIPFNKN<TState> where TState : struct, Enum
{
	private sealed class BBAMOIAPMIO : NMBBELBIHEO
	{
		private readonly Func<LLANCDDAKGA, Actor, bool> LFNIPDEBJCA;

		public BBAMOIAPMIO(Func<LLANCDDAKGA, Actor, bool> LFNIPDEBJCA)
		{
			this.LFNIPDEBJCA = LFNIPDEBJCA;
		}

		public bool NNANHFAGKBI(LLANCDDAKGA JDNMKPCKAOB, Actor HLENOEFFOKD)
		{
			return LFNIPDEBJCA(JDNMKPCKAOB, HLENOEFFOKD);
		}
	}

	private readonly Dictionary<string, GIGOCAHEJGE> BJFADKFHDDO = new Dictionary<string, GIGOCAHEJGE>();

	private GIGOCAHEJGE HMEADPFGPBP;

	private string KAMOOMIPGHD;

	private NMBBELBIHEO NCGNHIPAMLJ;

	public global::ICHKOPKDPLP<TState> IPJMNBGDEAL(NMBBELBIHEO NBFLHGBNAPM)
	{
		KIBNJNEKEJB();
		JLAIMIGDLFE();
		NCGNHIPAMLJ = NBFLHGBNAPM;
		return new global::ICHKOPKDPLP<TState>(this);
	}

	private void JLAIMIGDLFE()
	{
		if (HMEADPFGPBP == null)
		{
			HJFPGLEMNND("请先调用 State(枚举值)");
		}
	}

	public global::IMKFCIPFNKN<TState> FBDBFEKKMLF(Action<BEJJBEKIGDI> AAIAALOALPH)
	{
		MDGAAEDPHJC(3, AAIAALOALPH);
		return this;
	}

	private void MDGAAEDPHJC(int KDCDDHOLFNO, Action<BEJJBEKIGDI> AAIAALOALPH)
	{
		KIBNJNEKEJB();
		if (HMEADPFGPBP == null)
		{
			HJFPGLEMNND("请先调用 State(枚举值)");
			return;
		}
		BEJJBEKIGDI bEJJBEKIGDI = new BEJJBEKIGDI();
		AAIAALOALPH(bEJJBEKIGDI);
		GMMPKLKAHOM gMMPKLKAHOM = new GMMPKLKAHOM(bEJJBEKIGDI.CONMKNPOAPA.ToArray())
		{
			OBMPCABEPHF = "Hook"
		};
		switch (KDCDDHOLFNO)
		{
		case 1:
			HMEADPFGPBP.GDFIIIIBNKO = gMMPKLKAHOM;
			break;
		case 2:
			HMEADPFGPBP.LKOLLIOIEBI = gMMPKLKAHOM;
			break;
		case 3:
			HMEADPFGPBP.FBDBFEKKMLF = gMMPKLKAHOM;
			break;
		}
	}

	public global::ICHKOPKDPLP<TState> IPJMNBGDEAL(Func<LLANCDDAKGA, Actor, bool> NBFLHGBNAPM)
	{
		return IPJMNBGDEAL(new BBAMOIAPMIO(NBFLHGBNAPM));
	}

	private void KIBNJNEKEJB()
	{
		if (NCGNHIPAMLJ != null)
		{
			HJFPGLEMNND("悬空的 When：状态层 When 后必须接 ToState");
			NCGNHIPAMLJ = null;
		}
	}

	public static global::IMKFCIPFNKN<TState> CPHAJOBJLKL()
	{
		return new global::IMKFCIPFNKN<TState>();
	}

	public global::IMKFCIPFNKN<TState> GDFIIIIBNKO(Action<BEJJBEKIGDI> AAIAALOALPH)
	{
		MDGAAEDPHJC(1, AAIAALOALPH);
		return this;
	}

	public global::ICHKOPKDPLP<TState> IPJMNBGDEAL<T>() where T : NMBBELBIHEO, new()
	{
		return IPJMNBGDEAL(new T());
	}

	private void HJFPGLEMNND(string IHIJNGMLPPK)
	{
		Debug.LogError("[MotionGraph] " + IHIJNGMLPPK);
	}

	public JEDLKIMBIJL LCDPGLOIAGK()
	{
		KIBNJNEKEJB();
		if (HMEADPFGPBP == null)
		{
			Debug.LogError("[MotionGraph] Build 前没有声明任何状态");
			return JEDLKIMBIJL.KIOMHMGBHLJ(BJFADKFHDDO, null);
		}
		foreach (GIGOCAHEJGE value in BJFADKFHDDO.Values)
		{
			List<OFGIHMHCJBP> hLOFFOMFFJK = value.HLOFFOMFFJK;
			for (int i = 0; i < hLOFFOMFFJK.Count; i++)
			{
				if (!BJFADKFHDDO.ContainsKey(hLOFFOMFFJK.get_Item(i).KKGEHCPMFDC))
				{
					throw new InvalidOperationException("[MotionGraph] 状态 " + value.MOLMKCBPIAH + " 的转换目标 " + hLOFFOMFFJK.get_Item(i).KKGEHCPMFDC + " 未通过 State() 声明");
				}
			}
		}
		return JEDLKIMBIJL.KIOMHMGBHLJ(BJFADKFHDDO, KAMOOMIPGHD);
	}

	internal void BIOGIMPNNFH(TState IEELGIJIDAL)
	{
		JLAIMIGDLFE();
		if (NCGNHIPAMLJ == null)
		{
			HJFPGLEMNND("ToState 必须跟在 When 后面");
			return;
		}
		HMEADPFGPBP.HLOFFOMFFJK.Add(new OFGIHMHCJBP(NCGNHIPAMLJ, IEELGIJIDAL.ToString()));
		NCGNHIPAMLJ = null;
	}

	public global::IMKFCIPFNKN<TState> BFNMHCFDELN(TState DCNCKLOKFJM)
	{
		KIBNJNEKEJB();
		string text = DCNCKLOKFJM.ToString();
		HMEADPFGPBP = new GIGOCAHEJGE
		{
			MOLMKCBPIAH = text
		};
		BJFADKFHDDO.set_Item(text, HMEADPFGPBP);
		if (KAMOOMIPGHD == null)
		{
			KAMOOMIPGHD = text;
		}
		return this;
	}

	public global::IMKFCIPFNKN<TState> LKOLLIOIEBI(Action<BEJJBEKIGDI> AAIAALOALPH)
	{
		MDGAAEDPHJC(2, AAIAALOALPH);
		return this;
	}
}
