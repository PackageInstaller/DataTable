using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public abstract class IHFCEBPEJHG : DFKBMKJGBHE
{
	private enum BOIDMKDCAEB
	{
		Init,
		Enter,
		Update,
		End,
		Leave,
		Wait
	}

	[CompilerGenerated]
	private BOIDMKDCAEB FFOFOBKPMKD__BackingField;

	private List<HJDNOAMPNDA> EJLCBMBDJKG;

	private Queue<HJDNOAMPNDA> HEGPKEDKEMD;

	private HJDNOAMPNDA LEKOAGKLJHD;

	private Action NDCPBELAAHB;

	private BOIDMKDCAEB BFNMHCFDELN
	{
		[CompilerGenerated]
		get
		{
			return FFOFOBKPMKD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FFOFOBKPMKD__BackingField = value;
		}
	}

	public sealed override void LKOLLIOIEBI(global::HNKLHDJFJJL<LIEFDMJFIAB> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		if (BFNMHCFDELN != BOIDMKDCAEB.Update)
		{
			return;
		}
		int count = EJLCBMBDJKG.Count;
		int count2 = HEGPKEDKEMD.Count;
		if (count != 0 || count2 != 0 || LEKOAGKLJHD != null)
		{
			for (int num = count - 1; num >= 0; num--)
			{
				HJDNOAMPNDA hJDNOAMPNDA = EJLCBMBDJKG.get_Item(num);
				hJDNOAMPNDA.LKOLLIOIEBI(LPEDLCHNPJK);
				if (hJDNOAMPNDA.LBKEJKENBKG)
				{
					EJLCBMBDJKG.RemoveAt(num);
				}
			}
			if (LEKOAGKLJHD != null)
			{
				LEKOAGKLJHD.LKOLLIOIEBI(LPEDLCHNPJK);
				if (LEKOAGKLJHD.LBKEJKENBKG)
				{
					LEKOAGKLJHD = ((count2 > 0) ? HEGPKEDKEMD.Dequeue() : null);
				}
			}
			JCOEDHLJPIP();
		}
		else
		{
			BFNMHCFDELN = BOIDMKDCAEB.End;
			ALEAKJBMIJL();
			NDCPBELAAHB?.Invoke();
		}
	}

	protected virtual void OJJAEOOHCKB()
	{
	}

	protected virtual void FFCKIDCPOGO()
	{
	}

	public void CEICBFHCAME(HJDNOAMPNDA CKJJMCIMNJG)
	{
		if (BFNMHCFDELN != BOIDMKDCAEB.End)
		{
			BFNMHCFDELN = BOIDMKDCAEB.Update;
			EJLCBMBDJKG.Add(CKJJMCIMNJG);
		}
	}

	protected IHFCEBPEJHG()
	{
		//IL_0004: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0006: Stack underflow*/ < checked((nint)(uint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void IIOAPPODGNG()
	{
	}

	protected void JOLAGOIAAEH()
	{
		if (BFNMHCFDELN == BOIDMKDCAEB.Update)
		{
			KEJBODONFKH();
			BFNMHCFDELN = BOIDMKDCAEB.Wait;
		}
	}

	protected void HMCMDGIIIEA()
	{
		if (BFNMHCFDELN == BOIDMKDCAEB.Wait)
		{
			AOKPNMPIFDP();
			BFNMHCFDELN = BOIDMKDCAEB.Update;
		}
	}

	public sealed override void GDFIIIIBNKO(global::HNKLHDJFJJL<LIEFDMJFIAB> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		ODAAOFKFEFA();
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		BFNMHCFDELN = BOIDMKDCAEB.Enter;
		EJLCBMBDJKG.Clear();
		MADNNPCIJGL(LCHDHKPOFMB);
	}

	protected virtual void BACOJANLEIE()
	{
	}

	protected virtual void ALEAKJBMIJL()
	{
	}

	protected void EBMBDJLLLAK()
	{
		EJLCBMBDJKG.Clear();
		BFNMHCFDELN = BOIDMKDCAEB.Update;
	}

	public void OMGAIIFDGLO(HJDNOAMPNDA CKJJMCIMNJG)
	{
		if (BFNMHCFDELN != BOIDMKDCAEB.End)
		{
			BFNMHCFDELN = BOIDMKDCAEB.Update;
			if (LEKOAGKLJHD == null)
			{
				LEKOAGKLJHD = CKJJMCIMNJG;
			}
			else
			{
				HEGPKEDKEMD.Enqueue(CKJJMCIMNJG);
			}
		}
	}

	protected virtual void KEJBODONFKH()
	{
	}

	public sealed override void FAGHHFMMNLH(global::HNKLHDJFJJL<LIEFDMJFIAB> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		EJLCBMBDJKG = new List<HJDNOAMPNDA>();
		HEGPKEDKEMD = new Queue<HJDNOAMPNDA>();
		BFNMHCFDELN = BOIDMKDCAEB.Init;
		FFCKIDCPOGO();
	}

	protected virtual void JCOEDHLJPIP()
	{
	}

	protected virtual void ODAAOFKFEFA()
	{
	}

	public void HGALPMHFOJL(Action JJKNCOLEFOO)
	{
		NDCPBELAAHB = JJKNCOLEFOO;
	}

	public sealed override void OONPKLNIDAK(global::HNKLHDJFJJL<LIEFDMJFIAB> FFFGAJGEOLP)
	{
		base.OONPKLNIDAK(FFFGAJGEOLP);
		BACOJANLEIE();
	}

	public sealed override void FAHBAIGEDHJ(global::HNKLHDJFJJL<LIEFDMJFIAB> FFFGAJGEOLP, global::LKIEDBJHDOG<LIEFDMJFIAB> PPDCFMMNJGJ)
	{
		IIOAPPODGNG();
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		BFNMHCFDELN = BOIDMKDCAEB.Leave;
		OJJAEOOHCKB();
	}

	protected virtual void AOKPNMPIFDP()
	{
	}

	protected virtual void MADNNPCIJGL(object LCHDHKPOFMB = null)
	{
	}
}
