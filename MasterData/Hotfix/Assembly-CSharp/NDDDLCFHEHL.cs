using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Battle.Meta;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

public class NDDDLCFHEHL : PHGOAJEOCEM
{
	private BAOOGDJIBNK DEFHEDDLLEA;

	private Dictionary<StageSide, FNAIEGDGHMH> PIELNMOALFO = new Dictionary<StageSide, FNAIEGDGHMH>();

	private global::CBJBMMNFNCJ<FNAIEGDGHMH> CPBPBOBPFHN = new global::CBJBMMNFNCJ<FNAIEGDGHMH>(5);

	private Queue<string> LAAOJLPLFID = new Queue<string>();

	private Action DFGNBGAGELB;

	private Action NHILEMFJIGC;

	private Action NIKPAEEBMNE;

	public IReadOnlyDictionary<StageSide, FNAIEGDGHMH> FABAADAGKIK => PIELNMOALFO;

	public event Action JKIFOAKKBFF
	{
		add
		{
			DFGNBGAGELB = (Action)Delegate.Combine(DFGNBGAGELB, value);
		}
		remove
		{
			DFGNBGAGELB = (Action)Delegate.Remove(DFGNBGAGELB, value);
		}
	}

	public event Action BOOANDLFHCI
	{
		add
		{
			NHILEMFJIGC = (Action)Delegate.Combine(NHILEMFJIGC, value);
		}
		remove
		{
			NHILEMFJIGC = (Action)Delegate.Remove(NHILEMFJIGC, value);
		}
	}

	private string HJILKKJHDIL(CCNAJFDBDHA NJMOPBODHLJ)
	{
		Unique unique = new Unique(NJMOPBODHLJ.HDNOFLPMLOE);
		string text = Singleton<OGNDAJIEOHA>.Instance.HJDLFOCBJPE(Unique.MEKONCAOKFG(unique.ID));
		string text2 = $"{unique.BitId}";
		string text3 = NJMOPBODHLJ.ABMEBBLJBCA.ToString();
		string text4;
		string text5;
		string text6;
		switch (NJMOPBODHLJ.AOLNEMEDBHL.CJKLCFFNLKE)
		{
		case GGDHJOHFDPA.BJKMMHFNKIB.Ability:
		{
			HOOKCBGHHLC hOOKCBGHHLC2 = LKPKEOCIFAI.FHDAGNCLMFK(NJMOPBODHLJ.AOLNEMEDBHL.PIEMDGAANNC);
			text4 = "Ability";
			text5 = NJMOPBODHLJ.AOLNEMEDBHL.PIEMDGAANNC.ToString();
			text6 = $"{NJMOPBODHLJ.AOLNEMEDBHL.PIEMDGAANNC}-技能-{hOOKCBGHHLC2?.GEGFPOOFMCO?.MOLMKCBPIAH?.EFBNCCHMFCE ?? string.Empty}";
			break;
		}
		case GGDHJOHFDPA.BJKMMHFNKIB.Buff:
		{
			AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(NJMOPBODHLJ.AOLNEMEDBHL.GGFDMPGBHHE, ignoreEmpty: true);
			text4 = "Buff";
			text5 = NJMOPBODHLJ.AOLNEMEDBHL.GGFDMPGBHHE.ToString();
			text6 = $"{NJMOPBODHLJ.AOLNEMEDBHL.GGFDMPGBHHE}-Buff-{dataById?.MOLMKCBPIAH?.EFBNCCHMFCE ?? string.Empty}";
			break;
		}
		case GGDHJOHFDPA.BJKMMHFNKIB.LeaveSuppress:
			text4 = "LeaveSuppress";
			text5 = "0";
			text6 = "脱离压制状态";
			break;
		case GGDHJOHFDPA.BJKMMHFNKIB.ChipGlobalAbility:
		{
			HOOKCBGHHLC hOOKCBGHHLC = LKPKEOCIFAI.FHDAGNCLMFK(NJMOPBODHLJ.AOLNEMEDBHL.OKFEAGABAAN);
			text4 = "ChipGlobalAbility";
			text5 = NJMOPBODHLJ.AOLNEMEDBHL.OKFEAGABAAN.ToString();
			text6 = $"{NJMOPBODHLJ.AOLNEMEDBHL.OKFEAGABAAN}-芯片全局技能-{hOOKCBGHHLC?.GEGFPOOFMCO?.LOFOELMBDBM?.EFBNCCHMFCE ?? string.Empty}";
			break;
		}
		default:
			text4 = "None";
			text5 = "0";
			text6 = string.Empty;
			break;
		}
		return $"{{\"Camp\":\"{text3}\",\"CasterName\":\"{text}\",\"CasterId\":\"{text2}\",\"SourceType\":\"{text4}\",\"SourceId\":\"{text5}\",\"SourceName\":\"{text6}\",\"Damage\":{NJMOPBODHLJ.DOIKNOJGGDL},\"Turn\":{NJMOPBODHLJ.BEILDEGLDFI},\"Times\":1}}";
	}

	public long PBHPLHGENHL(StageSide JHFANBOIACB, long GJOAAGMCMKK)
	{
		if (PIELNMOALFO.TryGetValue(JHFANBOIACB, out var value))
		{
			return value.PBHPLHGENHL(GJOAAGMCMKK);
		}
		return 0L;
	}

	private void JIBIGCKJAOM()
	{
		foreach (KeyValuePair<StageSide, FNAIEGDGHMH> item in PIELNMOALFO)
		{
			CPBPBOBPFHN.GCOIBHGFMOC(item.Value);
		}
		PIELNMOALFO.Clear();
	}

	public void FKOHOJPEOKB(string IHIJNGMLPPK)
	{
		if (Singleton<OGNDAJIEOHA>.Instance != null)
		{
			LAAOJLPLFID.Enqueue(IHIJNGMLPPK);
		}
	}

	public void NPDMGKJOMDO()
	{
		EGAAFFHKAAL();
	}

	public void KMHEJNGOEBK(Action EKKHGACDHMG)
	{
		NIKPAEEBMNE = EKKHGACDHMG;
	}

	public void LEFEEHCOJEP(CCNAJFDBDHA NJMOPBODHLJ)
	{
		if (Singleton<OGNDAJIEOHA>.Instance != null)
		{
			if (PIELNMOALFO.ContainsKey(NJMOPBODHLJ.ABMEBBLJBCA))
			{
				PIELNMOALFO.get_Item(NJMOPBODHLJ.ABMEBBLJBCA).CFAGEAGKLIM(NJMOPBODHLJ);
			}
			else
			{
				FNAIEGDGHMH fNAIEGDGHMH = CPBPBOBPFHN.KIOMHMGBHLJ();
				fNAIEGDGHMH.CFAGEAGKLIM(NJMOPBODHLJ);
				PIELNMOALFO.Add(NJMOPBODHLJ.ABMEBBLJBCA, fNAIEGDGHMH);
			}
			HJILKKJHDIL(NJMOPBODHLJ);
			DFGNBGAGELB?.Invoke();
		}
	}

	public void DFNGGLDDPEN()
	{
		JIBIGCKJAOM();
		NIKPAEEBMNE?.Invoke();
	}

	private void OLJACLNGNHB()
	{
		if (LAAOJLPLFID.Count > 0)
		{
			MessageBox.FJCKNDEFDKB(LAAOJLPLFID.Dequeue());
		}
	}

	public void NMMJKOMMAJC()
	{
		JIBIGCKJAOM();
		NHILEMFJIGC?.Invoke();
	}

	private void EGAAFFHKAAL()
	{
		PlayerLoopSystem currentPlayerLoop = PlayerLoop.GetCurrentPlayerLoop();
		PlayerLoopSystem[] subSystemList = currentPlayerLoop.subSystemList;
		for (int i = 0; i < subSystemList.Length; i++)
		{
			if (subSystemList[i].type == typeof(Update))
			{
				ref PlayerLoopSystem.UpdateFunction updateDelegate = ref subSystemList[i].updateDelegate;
				updateDelegate = (PlayerLoopSystem.UpdateFunction)Delegate.Combine(updateDelegate, new PlayerLoopSystem.UpdateFunction(OLJACLNGNHB));
			}
		}
		PlayerLoop.SetPlayerLoop(currentPlayerLoop);
	}

	public OFDDNOLPMMG OGDOLOHDOGP(StageSide FGFDEEDIBAO, long IHCHOJFOAAJ)
	{
		if (!PIELNMOALFO.TryGetValue(FGFDEEDIBAO, out var value))
		{
			return null;
		}
		if (!value.GIPAJBKHLEA.TryGetValue(IHCHOJFOAAJ, out var value2))
		{
			return null;
		}
		return value2;
	}

	public void HCBCAEKIJLD(BAOOGDJIBNK BFKNIMAIGFG)
	{
		DEFHEDDLLEA = BFKNIMAIGFG;
	}
}
