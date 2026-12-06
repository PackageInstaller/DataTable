using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public abstract class INHMPGLAMAO : JDLFPCJFJHK
{
	[CompilerGenerated]
	private sealed class DPEBEJAIOPA
	{
		public Action<ulong> onFinished;

		public uint id;

		internal void FAEKDKJJBHH(object o)
		{
			onFinished(id);
		}

		public DPEBEJAIOPA()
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

	protected EAPNDGIMHNM PCCOADKMDPB;

	protected JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC CBHLMCCJJEE;

	protected JLDADOPBPLH.NHDDLPFOEMK.GILHBMOLCFH DFOMCONOGIE;

	protected AFGEFMIOIBP DEFPNGIMMEF;

	protected ulong DLBLBLDEPMJ;

	protected HIKBIPGBMCJ NENEFKAAIEO;

	private List<AJKNCHEJGEA> CODBJBELDJC;

	private float JOJLGAJLOBD = 0.3f;

	private float FKCIMFNFAJJ = 0.3f;

	private bool ELPCMFNEBAN;

	public bool OGLKPEKPCIA => ELPCMFNEBAN;

	public JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC IKDKPBFGCLO => CBHLMCCJJEE;

	protected AJKNCHEJGEA IGEEDENCGJL(float PBJNMIALFIJ, Action<object> PLMHMFLBDJA)
	{
		if (CODBJBELDJC == null)
		{
			CODBJBELDJC = new List<AJKNCHEJGEA>();
		}
		AJKNCHEJGEA aJKNCHEJGEA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(PBJNMIALFIJ, PLMHMFLBDJA);
		CODBJBELDJC.Add(aJKNCHEJGEA);
		return aJKNCHEJGEA;
	}

	public void HOBJOPKIAIN()
	{
		if (!ELPCMFNEBAN)
		{
			try
			{
				ELPCMFNEBAN = true;
				ENOAELMJGCG();
				GMCLLBHDDGA();
				NALMLFBHNBK();
				NENEFKAAIEO = null;
			}
			catch (Exception ex)
			{
				JPEAOPCAEDK.MLMGJKIELBH("执行OnFinish事件异常：" + ex);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnFinishedRichManEvent, null, null);
		}
	}

	protected void JIMOHDHHHHO(HIKBIPGBMCJ CCLJEOGLOGC, bool MIKODJNIDJE = false, Action EMPFAKAJIFH = null)
	{
		Singleton<GAHOKFNCHNN>.Instance.JIMOHDHHHHO(CCLJEOGLOGC, MIKODJNIDJE, EMPFAKAJIFH);
	}

	public abstract void NALMLFBHNBK();

	public void CFAGEAGKLIM(EAPNDGIMHNM IKDKPBFGCLO, AFGEFMIOIBP PGHCODDGAAP)
	{
		PCCOADKMDPB = IKDKPBFGCLO;
		DEFPNGIMMEF = PGHCODDGAAP;
		CBHLMCCJJEE = IKDKPBFGCLO.GILOFOEIIPF;
		try
		{
			GONOJHNEOEH(IKDKPBFGCLO.LCHDHKPOFMB);
		}
		catch (Exception ex)
		{
			JPEAOPCAEDK.MLMGJKIELBH("保存本地战报异常：" + ex);
		}
	}

	private void ENOAELMJGCG()
	{
		if (CODBJBELDJC == null)
		{
			return;
		}
		for (int i = 0; i < CODBJBELDJC.Count; i++)
		{
			AJKNCHEJGEA aJKNCHEJGEA = CODBJBELDJC.get_Item(i);
			if (!aJKNCHEJGEA.LLLONELJNAG)
			{
				aJKNCHEJGEA.OFCHJEBIIKP();
			}
		}
		CODBJBELDJC.Clear();
	}

	protected abstract void HPEMFOAJBLD(object LCHDHKPOFMB);

	protected void EHGFMGIPOBL(HIKBIPGBMCJ HLENOEFFOKD, bool GJNONNLBMBE = false)
	{
		if (HLENOEFFOKD != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.HideActorHudAllTip, HLENOEFFOKD, GJNONNLBMBE);
		}
	}

	protected virtual void GONOJHNEOEH(object LCHDHKPOFMB)
	{
	}

	protected virtual void GMCLLBHDDGA()
	{
	}

	protected void MFPAJKGDFOA(HIKBIPGBMCJ HLENOEFFOKD, NJJGJMCLEPJ BLBAOLKJKLI)
	{
		if (HLENOEFFOKD != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(DBPIFMNAPEO.ShowActorHudBubble, HLENOEFFOKD, BLBAOLKJKLI);
		}
	}

	protected bool MNHAANMACCH(uint IHCHOJFOAAJ, bool ELBBCJNIMMJ)
	{
		GameObject gameObject = null;
		gameObject = ((!ELBBCJNIMMJ) ? Singleton<KMLMIFNHHKP>.Instance.JOICIHLOJPC(IHCHOJFOAAJ).GOOKFMAHKFF : Singleton<HAPJHGJPHMA>.Instance.PJOPLFMLOPC(IHCHOJFOAAJ).HEBKNOICEHN.GBNCDMBLKMC());
		Vector3 vector = Singleton<GAHOKFNCHNN>.Instance.NKAPEHMHMDB.WorldToViewportPoint(gameObject.transform.position);
		if (vector.x > JOJLGAJLOBD && vector.x < 1f - JOJLGAJLOBD && vector.y > FKCIMFNFAJJ)
		{
			return vector.y < 1f - FKCIMFNFAJJ;
		}
		return false;
	}

	protected void OOOGCOOALJL(uint IHCHOJFOAAJ, bool ELBBCJNIMMJ, Action<ulong> FDMJBOPBBKA)
	{
		DPEBEJAIOPA CS_0024_003C_003E8__locals12 = new DPEBEJAIOPA();
		CS_0024_003C_003E8__locals12.onFinished = FDMJBOPBBKA;
		CS_0024_003C_003E8__locals12.id = IHCHOJFOAAJ;
		if (CS_0024_003C_003E8__locals12.onFinished == null)
		{
			return;
		}
		if (MNHAANMACCH(CS_0024_003C_003E8__locals12.id, ELBBCJNIMMJ))
		{
			CS_0024_003C_003E8__locals12.onFinished(CS_0024_003C_003E8__locals12.id);
			return;
		}
		if (ELBBCJNIMMJ)
		{
			HIKBIPGBMCJ hIKBIPGBMCJ = Singleton<HAPJHGJPHMA>.Instance.PJOPLFMLOPC(CS_0024_003C_003E8__locals12.id);
			if (hIKBIPGBMCJ == null)
			{
				JPEAOPCAEDK.MLMGJKIELBH($"指令Gene使用异常，收到不存在的人形ID：{CS_0024_003C_003E8__locals12.id}");
			}
			else
			{
				Singleton<GAHOKFNCHNN>.Instance.JIMOHDHHHHO(hIKBIPGBMCJ);
			}
		}
		else
		{
			EKKKHKMDFCI eKKKHKMDFCI = Singleton<KMLMIFNHHKP>.Instance.JOICIHLOJPC(CS_0024_003C_003E8__locals12.id);
			if (eKKKHKMDFCI == null)
			{
				JPEAOPCAEDK.MLMGJKIELBH($"指令Gene使用异常，收到不存在的地格ID：{CS_0024_003C_003E8__locals12.id}");
			}
			else
			{
				Singleton<GAHOKFNCHNN>.Instance.OMIMENABECG(eKKKHKMDFCI);
			}
		}
		IGEEDENCGJL(1f, (object o) =>
		{
			CS_0024_003C_003E8__locals12.onFinished(CS_0024_003C_003E8__locals12.id);
		});
	}

	protected void JIMOHDHHHHO(uint BEBDJEEGGFA, bool MIKODJNIDJE = false, Action EMPFAKAJIFH = null)
	{
		HIKBIPGBMCJ hIKBIPGBMCJ = Singleton<HAPJHGJPHMA>.Instance.PJOPLFMLOPC(BEBDJEEGGFA);
		if (hIKBIPGBMCJ == null)
		{
			EMPFAKAJIFH?.OIGDDKFNLFK();
		}
		else
		{
			JIMOHDHHHHO(hIKBIPGBMCJ, MIKODJNIDJE, EMPFAKAJIFH);
		}
	}

	protected void MFCPALMODFH(HIKBIPGBMCJ HLENOEFFOKD, DGALNBLAHJG BLBAOLKJKLI)
	{
		if (HLENOEFFOKD != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.ShowActorHudTip, HLENOEFFOKD, BLBAOLKJKLI);
		}
	}

	public abstract void GCOIBHGFMOC();

	public void DGFCIHCNDKP(EAPNDGIMHNM IKDKPBFGCLO, AFGEFMIOIBP PGHCODDGAAP)
	{
		PCCOADKMDPB = IKDKPBFGCLO;
		if (IKDKPBFGCLO.GILOFOEIIPF == null)
		{
			HOBJOPKIAIN();
			JPEAOPCAEDK.MLMGJKIELBH("执行OnExecute事件异常，richmanEvent是空的");
			return;
		}
		DEFPNGIMMEF = PGHCODDGAAP;
		CBHLMCCJJEE = IKDKPBFGCLO.GILOFOEIIPF;
		ELPCMFNEBAN = false;
		if (CBHLMCCJJEE == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("执行OnExecute事件异常，Event.Notify是空的");
			return;
		}
		if (NENEFKAAIEO == null)
		{
			NENEFKAAIEO = Singleton<HAPJHGJPHMA>.Instance.PLLACMJHICP();
		}
		try
		{
			HPEMFOAJBLD(IKDKPBFGCLO.LCHDHKPOFMB);
		}
		catch (Exception ex)
		{
			JPEAOPCAEDK.MLMGJKIELBH("执行OnExecute事件异常：" + ex);
			HOBJOPKIAIN();
		}
	}

	protected void GPCFBMEPGLM(HIKBIPGBMCJ HLENOEFFOKD)
	{
		if (HLENOEFFOKD != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(DBPIFMNAPEO.HideActorHudBubble, HLENOEFFOKD, null);
		}
	}
}
