using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;

public class NHDNBICOGCK
{
	private Queue<KAPJNNGHMLP> KFLOIFHEKEC;

	private Dictionary<JMMDAPJDKHB.PFLGGCMENCC, DMGCIIOCOKF> PKHJFACLNEG;

	private List<JMMDAPJDKHB> DAMGMNFOGFH;

	private int BHJEFHEBNKC;

	private NHBONKELLDN HNPHPMNMEPA;

	private void DJDHCBOKDCK()
	{
		HNPHPMNMEPA = HEKDJBGPPPO();
	}

	public bool INMPBBOHPKE()
	{
		return HNPHPMNMEPA != null;
	}

	public NHBONKELLDN BGCJOJFKLEG()
	{
		return HNPHPMNMEPA;
	}

	private bool IKPCGIMGDMA(List<NHBONKELLDN> LOCJHIDHKLI)
	{
		while (BHJEFHEBNKC < DAMGMNFOGFH.Count)
		{
			JMMDAPJDKHB jMMDAPJDKHB = DAMGMNFOGFH.get_Item(BHJEFHEBNKC);
			if (PKHJFACLNEG.TryGetValue(jMMDAPJDKHB.OCBKOKIHDOB, out var value))
			{
				NHBONKELLDN nHBONKELLDN = value.MFNGNLCPNOP(jMMDAPJDKHB);
				value.NHEKPBLPFAF(jMMDAPJDKHB);
				if (nHBONKELLDN != null)
				{
					LOCJHIDHKLI.Add(nHBONKELLDN);
					if (!nHBONKELLDN.LLMMFPDPAPD)
					{
						BHJEFHEBNKC++;
						break;
					}
				}
			}
			else
			{
				LoggerHelper.Error($"[GuildWar]没有实现服务器类型{jMMDAPJDKHB.OCBKOKIHDOB}的处理，对应数据将被舍弃");
			}
			BHJEFHEBNKC++;
		}
		return BHJEFHEBNKC >= DAMGMNFOGFH.Count;
	}

	private NHBONKELLDN HEKDJBGPPPO()
	{
		List<NHBONKELLDN> list = new List<NHBONKELLDN>();
		IKPCGIMGDMA(list);
		while (list.Count <= 0 && KFLOIFHEKEC.Count > 0)
		{
			if (BHJEFHEBNKC >= DAMGMNFOGFH.Count)
			{
				DAMGMNFOGFH.Clear();
				BHJEFHEBNKC = 0;
				KAPJNNGHMLP kAPJNNGHMLP = KFLOIFHEKEC.Dequeue();
				if (kAPJNNGHMLP.FKDGELDHGHP != JMMDAPJDKHB.JFIHFKOCMFJ.LIJBIIBDFIH.Normal)
				{
					LoggerHelper.Error($"[GuildWar]行为异常，ErrorCode: {kAPJNNGHMLP.FKDGELDHGHP}");
					return new PLCJACLMOMK
					{
						EPEJJECNEBJ = (LLLAEFENGBB panel) =>
						{
							panel.ABFDBJEKBEH(Singleton<EJNANJKMKOA>.Instance.GHKDLFOIFMM());
						}
					};
				}
				DAMGMNFOGFH.AddRange(kAPJNNGHMLP.CPCEHLFOJDP);
			}
			if (IKPCGIMGDMA(list))
			{
				DAMGMNFOGFH.Clear();
			}
		}
		if (list.Count > 0)
		{
			if (list.Count == 1)
			{
				return list.get_Item(0);
			}
			return new ANKKIJJJMLD
			{
				LOCJHIDHKLI = list
			};
		}
		return null;
	}

	public NHDNBICOGCK()
	{
		KFLOIFHEKEC = new Queue<KAPJNNGHMLP>(4);
		DAMGMNFOGFH = new List<JMMDAPJDKHB>();
		PKHJFACLNEG = new Dictionary<JMMDAPJDKHB.PFLGGCMENCC, DMGCIIOCOKF>
		{
			{
				JMMDAPJDKHB.PFLGGCMENCC.UpTurn,
				new KMDGBIOFINK()
			},
			{
				JMMDAPJDKHB.PFLGGCMENCC.UpGunGroup,
				new HEJEDEBGAAO()
			},
			{
				JMMDAPJDKHB.PFLGGCMENCC.UpEnemyGroup,
				new OCOCKFDNDFL()
			},
			{
				JMMDAPJDKHB.PFLGGCMENCC.UpCollect,
				new PCCBAJJEAJE()
			},
			{
				JMMDAPJDKHB.PFLGGCMENCC.UpActionPoint,
				new GFCMBABFBOI()
			},
			{
				JMMDAPJDKHB.PFLGGCMENCC.PendingSettle,
				new LONKKGGDPLO()
			},
			{
				JMMDAPJDKHB.PFLGGCMENCC.PendingSelectEvent,
				new LBJPAALGKKK()
			},
			{
				JMMDAPJDKHB.PFLGGCMENCC.EnemyNextPosition,
				new OMPCHPJHHEE()
			},
			{
				JMMDAPJDKHB.PFLGGCMENCC.EnemyCombat,
				new HFGJANGCDFD()
			},
			{
				JMMDAPJDKHB.PFLGGCMENCC.CollectSettle,
				new NBBBFEIDFLG()
			},
			{
				JMMDAPJDKHB.PFLGGCMENCC.CombatResult,
				new AANFKBAHCFF()
			},
			{
				JMMDAPJDKHB.PFLGGCMENCC.UpMapNode,
				new FJDFDBFFKEM()
			},
			{
				JMMDAPJDKHB.PFLGGCMENCC.SpawnReinforce,
				new NOEJJOJJJJL()
			},
			{
				JMMDAPJDKHB.PFLGGCMENCC.UpSuppression,
				new ANEDOPCJJBM()
			},
			{
				JMMDAPJDKHB.PFLGGCMENCC.TakeBackList,
				new IFEEECJADAJ()
			},
			{
				JMMDAPJDKHB.PFLGGCMENCC.TakeBackPreview,
				new FNLFBBLMGGC()
			},
			{
				JMMDAPJDKHB.PFLGGCMENCC.TakeBackInfo,
				new LEOLJKJIFLJ()
			},
			{
				JMMDAPJDKHB.PFLGGCMENCC.UpInvestigationPoint,
				new GPMMCPICPFE()
			}
		};
	}

	public void GEBFKENDAEM()
	{
		while (HEKDJBGPPPO() != null)
		{
		}
		HNPHPMNMEPA = null;
	}

	public void MPKHNNKJKKA()
	{
		HNPHPMNMEPA = null;
		DJDHCBOKDCK();
	}

	public void JJJHPAMCIJF(KAPJNNGHMLP OBKOKKNMNKE)
	{
		KFLOIFHEKEC.Enqueue(OBKOKKNMNKE);
		if (!INMPBBOHPKE())
		{
			DJDHCBOKDCK();
		}
	}

	public void NIJCKENBIHJ()
	{
		KFLOIFHEKEC.Clear();
		HNPHPMNMEPA = null;
		DAMGMNFOGFH.Clear();
		BHJEFHEBNKC = 0;
	}
}
