using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public abstract class DNHIMAGHNJB : KNGJJKOEDGO
{
	private enum EGKBKJFAOCE
	{
		Init,
		Enter,
		Update,
		End,
		Leave,
		Wait
	}

	[CompilerGenerated]
	private EGKBKJFAOCE FFOFOBKPMKD__BackingField;

	private List<MHJOJFPMDEA> EJLCBMBDJKG;

	private Queue<MHJOJFPMDEA> HEGPKEDKEMD;

	private MHJOJFPMDEA LEKOAGKLJHD;

	private Action NDCPBELAAHB;

	private EGKBKJFAOCE BFNMHCFDELN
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

	protected virtual void FFCKIDCPOGO()
	{
	}

	protected virtual void ODAAOFKFEFA()
	{
	}

	protected virtual void BACOJANLEIE()
	{
	}

	protected virtual void MADNNPCIJGL(object LCHDHKPOFMB = null)
	{
	}

	protected void EBMBDJLLLAK()
	{
		EJLCBMBDJKG.Clear();
		BFNMHCFDELN = EGKBKJFAOCE.Update;
	}

	protected virtual void JCOEDHLJPIP()
	{
	}

	protected virtual void ALEAKJBMIJL()
	{
	}

	protected virtual void IIOAPPODGNG()
	{
	}

	protected virtual void AOKPNMPIFDP()
	{
	}

	public sealed override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KFCNEGEPMIK> FFFGAJGEOLP, global::LKIEDBJHDOG<KFCNEGEPMIK> PPDCFMMNJGJ)
	{
		IIOAPPODGNG();
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		BFNMHCFDELN = EGKBKJFAOCE.Leave;
		OJJAEOOHCKB();
	}

	public sealed override void GDFIIIIBNKO(global::HNKLHDJFJJL<KFCNEGEPMIK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		ODAAOFKFEFA();
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		BFNMHCFDELN = EGKBKJFAOCE.Enter;
		EJLCBMBDJKG.Clear();
		MADNNPCIJGL(LCHDHKPOFMB);
	}

	protected void HMCMDGIIIEA()
	{
		if (BFNMHCFDELN == EGKBKJFAOCE.Wait)
		{
			AOKPNMPIFDP();
			BFNMHCFDELN = EGKBKJFAOCE.Update;
		}
	}

	protected void JOLAGOIAAEH()
	{
		if (BFNMHCFDELN == EGKBKJFAOCE.Update)
		{
			KEJBODONFKH();
			BFNMHCFDELN = EGKBKJFAOCE.Wait;
		}
	}

	public sealed override void OONPKLNIDAK(global::HNKLHDJFJJL<KFCNEGEPMIK> FFFGAJGEOLP)
	{
		base.OONPKLNIDAK(FFFGAJGEOLP);
		BACOJANLEIE();
	}

	public void HGALPMHFOJL(Action JJKNCOLEFOO)
	{
		NDCPBELAAHB = JJKNCOLEFOO;
	}

	protected virtual void KEJBODONFKH()
	{
	}

	public void CEICBFHCAME(MHJOJFPMDEA CKJJMCIMNJG)
	{
		if (BFNMHCFDELN != EGKBKJFAOCE.End)
		{
			BFNMHCFDELN = EGKBKJFAOCE.Update;
			EJLCBMBDJKG.Add(CKJJMCIMNJG);
		}
	}

	public sealed override void FAGHHFMMNLH(global::HNKLHDJFJJL<KFCNEGEPMIK> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		BFNMHCFDELN = EGKBKJFAOCE.Init;
		FFCKIDCPOGO();
	}

	public sealed override void LKOLLIOIEBI(global::HNKLHDJFJJL<KFCNEGEPMIK> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		if (BFNMHCFDELN != EGKBKJFAOCE.Update)
		{
			return;
		}
		int count = EJLCBMBDJKG.Count;
		int count2 = HEGPKEDKEMD.Count;
		if (count != 0 || count2 != 0 || LEKOAGKLJHD != null)
		{
			for (int num = count - 1; num >= 0; num--)
			{
				MHJOJFPMDEA mHJOJFPMDEA = EJLCBMBDJKG.get_Item(num);
				mHJOJFPMDEA.LKOLLIOIEBI(LPEDLCHNPJK);
				if (mHJOJFPMDEA.LBKEJKENBKG)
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
			BFNMHCFDELN = EGKBKJFAOCE.End;
			ALEAKJBMIJL();
			NDCPBELAAHB?.Invoke();
		}
	}

	protected virtual void OJJAEOOHCKB()
	{
	}

	public void OMGAIIFDGLO(MHJOJFPMDEA CKJJMCIMNJG)
	{
		if (BFNMHCFDELN != EGKBKJFAOCE.End)
		{
			BFNMHCFDELN = EGKBKJFAOCE.Update;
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

	protected DNHIMAGHNJB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xF7*/;
		}
	}
}
