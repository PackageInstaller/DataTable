using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class IHAJHKNEJLN
{
	public enum IMFJPCNMBHN
	{
		Wait,
		Execute,
		Complete
	}

	public interface NMNJKKNMKOI
	{
		string JFOIFGNFLPH { get; }

		bool GPMPLJNHCBK();

		float GHBEGOKKOIM();

		bool ONLPMPFPNBC();

		bool DGFCIHCNDKP();
	}

	public abstract class GCEEOBPEALE : NMNJKKNMKOI
	{
		private float JEMPFKMFOPL;

		protected float EAAJALKOHIH = 60f;

		[CompilerGenerated]
		private string LJBGHBPDHJE__BackingField;

		[CompilerGenerated]
		private IMFJPCNMBHN FFOFOBKPMKD__BackingField;

		public string JFOIFGNFLPH
		{
			[CompilerGenerated]
			get
			{
				return LJBGHBPDHJE__BackingField;
			}
			[CompilerGenerated]
			protected set
			{
				LJBGHBPDHJE__BackingField = value;
			}
		}

		public IMFJPCNMBHN BFNMHCFDELN
		{
			[CompilerGenerated]
			get
			{
				return FFOFOBKPMKD__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				FFOFOBKPMKD__BackingField = value;
			}
		}

		public bool GPMPLJNHCBK()
		{
			return MLGPBBBLFPD();
		}

		protected abstract bool MLGPBBBLFPD();

		public float GHBEGOKKOIM()
		{
			return Time.unscaledTime - JEMPFKMFOPL;
		}

		protected abstract bool HPEMFOAJBLD();

		protected abstract bool ICAOIJDCJDO();

		public bool DGFCIHCNDKP()
		{
			if (BFNMHCFDELN != IMFJPCNMBHN.Wait)
			{
				return false;
			}
			JEMPFKMFOPL = Time.unscaledTime;
			bool flag = HPEMFOAJBLD();
			if (flag)
			{
				BFNMHCFDELN = IMFJPCNMBHN.Execute;
			}
			return flag;
		}

		public bool ONLPMPFPNBC()
		{
			bool flag = GHBEGOKKOIM() > EAAJALKOHIH;
			if (flag)
			{
				ICGIBJMKKJL.HCACLDKOOCC("{0}  超过了被允许的最大加载时间 {1}s", GetType(), EAAJALKOHIH);
				DJDADIAEJPF();
			}
			return ICAOIJDCJDO() | flag;
		}

		protected virtual void DJDADIAEJPF()
		{
		}

		public GCEEOBPEALE()
		{
			JFOIFGNFLPH = GetType().Name;
		}
	}

	private List<NMNJKKNMKOI> NICECEHEJPH = new List<NMNJKKNMKOI>();

	private IMFJPCNMBHN DCNCKLOKFJM;

	private HashSet<NMNJKKNMKOI> MEJLADMCJDI = new HashSet<NMNJKKNMKOI>();

	public void ENHGKCMCIEN(NMNJKKNMKOI CALAGKJPPDG)
	{
		if (CALAGKJPPDG.GPMPLJNHCBK())
		{
			NICECEHEJPH.Add(CALAGKJPPDG);
			if (DCNCKLOKFJM == IMFJPCNMBHN.Execute)
			{
				MFPFJJGGMOL();
			}
		}
	}

	public bool JGOAMKLHFLC()
	{
		return IMFJPCNMBHN.Execute == DCNCKLOKFJM;
	}

	public void GGMBBFPLMHH()
	{
		NICECEHEJPH.Clear();
		DCNCKLOKFJM = IMFJPCNMBHN.Wait;
		MEJLADMCJDI.Clear();
	}

	public bool MFPFJJGGMOL()
	{
		if (DCNCKLOKFJM == IMFJPCNMBHN.Execute)
		{
			return false;
		}
		for (int i = 0; i < NICECEHEJPH.Count; i++)
		{
			try
			{
				NMNJKKNMKOI nMNJKKNMKOI = NICECEHEJPH.get_Item(i);
				if (nMNJKKNMKOI != null && nMNJKKNMKOI.DGFCIHCNDKP())
				{
					MEJLADMCJDI.Add(NICECEHEJPH.get_Item(i));
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
		DCNCKLOKFJM = IMFJPCNMBHN.Execute;
		return true;
	}

	public bool ONLPMPFPNBC()
	{
		if (IMFJPCNMBHN.Execute == DCNCKLOKFJM && MEJLADMCJDI.Count <= 0)
		{
			return true;
		}
		for (int num = NICECEHEJPH.Count - 1; num >= 0; num--)
		{
			try
			{
				NMNJKKNMKOI nMNJKKNMKOI = NICECEHEJPH.get_Item(num);
				if (MEJLADMCJDI.Contains(nMNJKKNMKOI) && nMNJKKNMKOI.ONLPMPFPNBC())
				{
					ICGIBJMKKJL.JDBICMFCDPD("Task = {0}  加载完成经过了 {1} s", NICECEHEJPH.get_Item(num).JFOIFGNFLPH, NICECEHEJPH.get_Item(num).GHBEGOKKOIM());
					MEJLADMCJDI.Remove(nMNJKKNMKOI);
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
				MEJLADMCJDI.Remove(NICECEHEJPH.get_Item(num));
			}
		}
		if (IMFJPCNMBHN.Execute == DCNCKLOKFJM)
		{
			return MEJLADMCJDI.Count <= 0;
		}
		return false;
	}
}
