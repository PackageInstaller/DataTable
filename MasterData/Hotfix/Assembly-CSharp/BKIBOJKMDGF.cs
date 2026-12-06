using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class BKIBOJKMDGF : global::MMAJNENNFBA<BKIBOJKMDGF>
{
	public enum IMLKHBGGFNB
	{
		Normal,
		Skin
	}

	public struct DGHOOFOGILB
	{
		public IMLKHBGGFNB NLCEOGLCJCH;

		public uint ADPLOHIMJGG;

		public CAJKOMHLFBI JKBFIAPPDKF;
	}

	private uint ABMLMEGADHM;

	private uint NPPHHBJOLBA;

	private bool KBAFNOEENGC;

	private DCMHGCFPOID KLDKGHDOHGA;

	private Dictionary<uint, Queue<DGHOOFOGILB>> IFCFIOKCCHG;

	private Dictionary<uint, Queue<DGHOOFOGILB>> PAHKOGLJABF = new Dictionary<uint, Queue<DGHOOFOGILB>>();

	private Dictionary<IMLKHBGGFNB, DCMHGCFPOID> LAEJIAOJMKJ;

	public void PNMNCBGBPBL(DGHOOFOGILB DMLAAAJAFLL)
	{
		if (PAHKOGLJABF.ContainsKey(DMLAAAJAFLL.ADPLOHIMJGG))
		{
			PAHKOGLJABF.get_Item(DMLAAAJAFLL.ADPLOHIMJGG).Enqueue(DMLAAAJAFLL);
			return;
		}
		PAHKOGLJABF.Add(DMLAAAJAFLL.ADPLOHIMJGG, new Queue<DGHOOFOGILB>());
		PAHKOGLJABF.get_Item(DMLAAAJAFLL.ADPLOHIMJGG).Enqueue(DMLAAAJAFLL);
	}

	public override void AOLIBMFIGEL()
	{
		base.AOLIBMFIGEL();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1135u, JFDGDBJLMHI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1302u, PAFFFEENJIE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1301u, KEGBJDIEOHI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(GILGKFNCDMO.OnPushCeilShowFinished, FGDEGHJDJPF);
	}

	public bool JLLIPFJHHCH()
	{
		return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(41001u);
	}

	private void FGDEGHJDJPF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KLDKGHDOHGA = null;
		KBAFNOEENGC = false;
		CEMHPLJHMPO();
	}

	public bool NMGPAIDPAEH()
	{
		if (IFCFIOKCCHG == null)
		{
			OMHBDJDDMFG();
		}
		if (!JLLIPFJHHCH())
		{
			return false;
		}
		if (KBAFNOEENGC)
		{
			return false;
		}
		if (IFCFIOKCCHG.ContainsKey(554u))
		{
			foreach (DGHOOFOGILB item in IFCFIOKCCHG.get_Item(554u))
			{
				DCMHGCFPOID dCMHGCFPOID = BEJALIADDDI(item.NLCEOGLCJCH);
				if (dCMHGCFPOID != null)
				{
					dCMHGCFPOID.PKBKGFGNFBL(item);
					if (dCMHGCFPOID.DGBNJALIEEL() && dCMHGCFPOID.IKPHNMFMKJD())
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public void ODPIBPOALJI(uint BNPCHPFMIDM, uint HOGLBADKGOG)
	{
		NJOOFBFHBHB nJOOFBFHBHB = new NJOOFBFHBHB(1u, NPPHHBJOLBA, BNPCHPFMIDM, HOGLBADKGOG);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.PopupPushLog, null, nJOOFBFHBHB);
	}

	private bool EBDJLFNEAHM()
	{
		if (!JLLIPFJHHCH())
		{
			return false;
		}
		if (KBAFNOEENGC)
		{
			return false;
		}
		if (KECMOMBLHJL.DDKKIEHMBEG)
		{
			return false;
		}
		if (Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
		{
			return false;
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN(KOOODOBOGBA.OFPKOLFGBEM.BattleUI) ?? Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN();
		if (mCCHHLJGDBF == null)
		{
			return false;
		}
		if (mCCHHLJGDBF.HHGKCNAGDMH)
		{
			return false;
		}
		if (!mCCHHLJGDBF.OLMPADPKALC())
		{
			return false;
		}
		return true;
	}

	public void HIEEPMPIBJD()
	{
		if (IFCFIOKCCHG != null)
		{
			IFCFIOKCCHG.Clear();
			IFCFIOKCCHG = null;
		}
		if (PAHKOGLJABF != null)
		{
			PAHKOGLJABF.Clear();
		}
	}

	private void PAFFFEENJIE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CEMHPLJHMPO();
	}

	public void CNNFJKACDIP()
	{
		if (PAHKOGLJABF.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, Queue<DGHOOFOGILB>> item in PAHKOGLJABF)
		{
			if (IFCFIOKCCHG.ContainsKey(item.Key))
			{
				while (item.Value.Count > 0)
				{
					IFCFIOKCCHG.get_Item(item.Key).Enqueue(item.Value.Dequeue());
				}
				continue;
			}
			IFCFIOKCCHG.Add(item.Key, new Queue<DGHOOFOGILB>());
			while (item.Value.Count > 0)
			{
				IFCFIOKCCHG.get_Item(item.Key).Enqueue(item.Value.Dequeue());
			}
		}
		PAHKOGLJABF.Clear();
	}

	public bool CEMHPLJHMPO()
	{
		if (IFCFIOKCCHG == null)
		{
			OMHBDJDDMFG();
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN(KOOODOBOGBA.OFPKOLFGBEM.BattleUI) ?? Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN();
		if (mCCHHLJGDBF == null)
		{
			return false;
		}
		uint nHKPCEKHMKG = (uint)mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG;
		if (ABMLMEGADHM != nHKPCEKHMKG)
		{
			CNNFJKACDIP();
			ABMLMEGADHM = nHKPCEKHMKG;
		}
		if (!IFCFIOKCCHG.ContainsKey(nHKPCEKHMKG))
		{
			return false;
		}
		if (!EBDJLFNEAHM())
		{
			return false;
		}
		Queue<DGHOOFOGILB> queue = IFCFIOKCCHG.get_Item(nHKPCEKHMKG);
		if (queue != null && queue.Count > 0)
		{
			DGHOOFOGILB dMLAAAJAFLL = queue.Dequeue();
			KLDKGHDOHGA = BEJALIADDDI(dMLAAAJAFLL.NLCEOGLCJCH);
			if (KLDKGHDOHGA != null)
			{
				LoggerHelper.Info($"[PushSystem] Execute PushCeil ID: {dMLAAAJAFLL.JKBFIAPPDKF.AOEIKJKPOFL}");
				KBAFNOEENGC = true;
				NPPHHBJOLBA = nHKPCEKHMKG;
				KLDKGHDOHGA.DGFCIHCNDKP(dMLAAAJAFLL);
				return true;
			}
		}
		return false;
	}

	private void OMHBDJDDMFG()
	{
		IFCFIOKCCHG = new Dictionary<uint, Queue<DGHOOFOGILB>>();
		List<MHEKGGDFOOC> list = LKPKEOCIFAI.NHLCBAONBCP.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			FCMLMNHKGGN dataById = LKPKEOCIFAI.HAAJHHCGBFJ.GetDataById(list.get_Item(i).NBEHNODMOJC);
			List<CAJKOMHLFBI> list2 = new List<CAJKOMHLFBI>();
			foreach (uint item in list.get_Item(i).AOMCNIGLHCH)
			{
				CAJKOMHLFBI dataById2 = LKPKEOCIFAI.KNIKGDIBAPG.GetDataById(item);
				list2.Add(dataById2);
			}
			list2.Sort((CAJKOMHLFBI a, CAJKOMHLFBI b) =>
			{
				if (a.IEHIOEDNFAH != b.HDLBLNMJEIF)
				{
					if (a.HDLBLNMJEIF >= b.HDLBLNMJEIF)
					{
						return 1;
					}
					return -1;
				}
				return (a.AOEIKJKPOFL >= b.AOEIKJKPOFL) ? 1 : (-1);
			});
			Queue<DGHOOFOGILB> queue = new Queue<DGHOOFOGILB>();
			foreach (CAJKOMHLFBI item2 in list2)
			{
				queue.Enqueue(new DGHOOFOGILB
				{
					NLCEOGLCJCH = IMLKHBGGFNB.Normal,
					ADPLOHIMJGG = dataById.PKEGLMIMGBJ,
					JKBFIAPPDKF = item2
				});
			}
			IFCFIOKCCHG.Add(dataById.PKEGLMIMGBJ, queue);
		}
	}

	public override void ClearSysData()
	{
		base.ClearSysData();
		if (LAEJIAOJMKJ != null)
		{
			foreach (KeyValuePair<IMLKHBGGFNB, DCMHGCFPOID> item in LAEJIAOJMKJ)
			{
				item.Value.GCOIBHGFMOC();
			}
			LAEJIAOJMKJ.Clear();
			LAEJIAOJMKJ = null;
		}
		if (IFCFIOKCCHG != null)
		{
			IFCFIOKCCHG.Clear();
			IFCFIOKCCHG = null;
		}
		if (PAHKOGLJABF != null)
		{
			PAHKOGLJABF.Clear();
		}
	}

	private void KEGBJDIEOHI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CEMHPLJHMPO();
	}

	private void JFDGDBJLMHI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CEMHPLJHMPO();
	}

	public DCMHGCFPOID BEJALIADDDI(IMLKHBGGFNB PAPJDGEPNMB)
	{
		if (LAEJIAOJMKJ == null || !LAEJIAOJMKJ.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return null;
		}
		return value;
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		if (LAEJIAOJMKJ == null)
		{
			LAEJIAOJMKJ = new Dictionary<IMLKHBGGFNB, DCMHGCFPOID>();
		}
		LAEJIAOJMKJ.set_Item(IMLKHBGGFNB.Normal, (DCMHGCFPOID)new NBAMAPPAEJO());
		LAEJIAOJMKJ.set_Item(IMLKHBGGFNB.Skin, (DCMHGCFPOID)new NODEMLBCAMJ());
		Singleton<MessageSystemEx>.Instance.AddListener(1135u, JFDGDBJLMHI);
		Singleton<MessageSystemEx>.Instance.AddListener(1302u, PAFFFEENJIE);
		Singleton<MessageSystemEx>.Instance.AddListener(1301u, KEGBJDIEOHI);
		Singleton<MessageSystemEx>.Instance.AddListener(GILGKFNCDMO.OnPushCeilShowFinished, FGDEGHJDJPF);
	}
}
