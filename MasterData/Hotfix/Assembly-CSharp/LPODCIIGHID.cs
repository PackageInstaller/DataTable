using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommonFrameWork;
using Google.Protobuf;

public static class LPODCIIGHID
{
	private static Dictionary<FPDPCLKGMJF, GGIHFEKIBIG> MJLKBOOHIBN = typeof(FPDPCLKGMJF).EIPKLIJJKHA<FPDPCLKGMJF, GGIHFEKIBIG>();

	private static Dictionary<AFKDMDMGOAJ, FPDPCLKGMJF> FDIIKCGIMFI = new Dictionary<AFKDMDMGOAJ, FPDPCLKGMJF>
	{
		{
			AFKDMDMGOAJ.MsgCsDarkZoneGetWeeklyInfo,
			FPDPCLKGMJF.Main
		},
		{
			AFKDMDMGOAJ.MsgScDarkZoneGetWeeklyInfo,
			FPDPCLKGMJF.Main
		},
		{
			AFKDMDMGOAJ.MsgCsDarkZoneSetWeeklyDifficulty,
			FPDPCLKGMJF.Main
		},
		{
			AFKDMDMGOAJ.MsgScDarkZoneSetWeeklyDifficulty,
			FPDPCLKGMJF.Main
		},
		{
			AFKDMDMGOAJ.MsgCsDarkZoneTalentReset,
			FPDPCLKGMJF.Main
		},
		{
			AFKDMDMGOAJ.MsgScDarkZoneTalentReset,
			FPDPCLKGMJF.Main
		},
		{
			AFKDMDMGOAJ.MsgCsDarkZoneTalentUnlock,
			FPDPCLKGMJF.Main
		},
		{
			AFKDMDMGOAJ.MsgScDarkZoneTalentUnlock,
			FPDPCLKGMJF.Main
		}
	};

	public static void LAJFHCIHOJL<T>(AFKDMDMGOAJ NBMBAPLLECB, Action<T> BIFACLNMOCC, FPDPCLKGMJF DPHKIJKNJMH = FPDPCLKGMJF.Auto) where T : IMessage, new()
	{
		switch (NBMBAPLLECB.JMOADHMBBAF(DPHKIJKNJMH))
		{
		case FPDPCLKGMJF.Main:
			Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL(NBMBAPLLECB, BIFACLNMOCC);
			break;
		case FPDPCLKGMJF.DarkZone:
			POAKOALJNFE.DHOCOAHDNHP(NBMBAPLLECB, BIFACLNMOCC);
			break;
		}
	}

	public static ushort DPLNDOADFLM<T>(T OJONEPKHCFD, FPMEMJGMAJF LCFOKDFLPPJ = null) where T : IMessage<T>, DJNHOCIIBMF
	{
		return PJJDODHEOAJ(OJONEPKHCFD, LCFOKDFLPPJ, FPDPCLKGMJF.DarkZone);
	}

	[KLHOELNDKEP]
	public static async Task<(TRes, OOBABDMOAKP)> OGFHOPDKPGI<TRes, TReq>(this TReq OJONEPKHCFD, FPDPCLKGMJF DPHKIJKNJMH = FPDPCLKGMJF.Auto) where TRes : IMessage where TReq : IMessage<TReq>, DJNHOCIIBMF
	{
		(TRes, OOBABDMOAKP) result = default;
		switch (OJONEPKHCFD.JMOADHMBBAF(DPHKIJKNJMH))
		{
		case FPDPCLKGMJF.Main:
			result = await Singleton<OLOPEGPBALI>.Instance.OGFHOPDKPGI<TRes, TReq>(OJONEPKHCFD);
			break;
		case FPDPCLKGMJF.DarkZone:
			result = await POAKOALJNFE.BODECLBLEPL<TRes, TReq>(OJONEPKHCFD);
			break;
		}
		return result;
	}

	public static ushort PJJDODHEOAJ<T>(T OJONEPKHCFD, FPMEMJGMAJF LCFOKDFLPPJ = null, FPDPCLKGMJF DPHKIJKNJMH = FPDPCLKGMJF.Auto) where T : IMessage<T>, DJNHOCIIBMF
	{
		ushort result = 0;
		switch (OJONEPKHCFD.JMOADHMBBAF(DPHKIJKNJMH))
		{
		case FPDPCLKGMJF.Main:
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(OJONEPKHCFD, LCFOKDFLPPJ);
			break;
		case FPDPCLKGMJF.DarkZone:
			POAKOALJNFE.NJPJFHCHIMP(OJONEPKHCFD, LCFOKDFLPPJ);
			break;
		case FPDPCLKGMJF.DarKov:
			Singleton<OLOPEGPBALI>.Instance.KOBCNEKLFNO(OJONEPKHCFD, LCFOKDFLPPJ);
			break;
		}
		return result;
	}

	public static FPDPCLKGMJF JMOADHMBBAF(this DJNHOCIIBMF OJONEPKHCFD, FPDPCLKGMJF DPHKIJKNJMH)
	{
		return ((AFKDMDMGOAJ)OJONEPKHCFD.KGGCAEPMFHB()).JMOADHMBBAF(DPHKIJKNJMH);
	}

	[KLHOELNDKEP]
	public static async Task<BFCJMANMJJF> OGFHOPDKPGI<T>(T OJONEPKHCFD, FPDPCLKGMJF DPHKIJKNJMH = FPDPCLKGMJF.Auto) where T : IMessage<T>, DJNHOCIIBMF
	{
		BFCJMANMJJF result = null;
		switch (OJONEPKHCFD.JMOADHMBBAF(DPHKIJKNJMH))
		{
		case FPDPCLKGMJF.Main:
			result = await Singleton<OLOPEGPBALI>.Instance.OGFHOPDKPGI(OJONEPKHCFD);
			break;
		case FPDPCLKGMJF.DarkZone:
			result = await POAKOALJNFE.BODECLBLEPL(OJONEPKHCFD);
			break;
		}
		return result;
	}

	public static void GGBAEPMBPOH<T>(AFKDMDMGOAJ NBMBAPLLECB, Action<T> KEIPGPGGGPB, FPDPCLKGMJF DPHKIJKNJMH = FPDPCLKGMJF.Auto) where T : IMessage, new()
	{
		switch (NBMBAPLLECB.JMOADHMBBAF(DPHKIJKNJMH))
		{
		case FPDPCLKGMJF.Main:
			Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH(NBMBAPLLECB, KEIPGPGGGPB);
			break;
		case FPDPCLKGMJF.DarkZone:
			POAKOALJNFE.KGENMICNKGG(NBMBAPLLECB, KEIPGPGGGPB);
			break;
		}
	}

	public static FPDPCLKGMJF JMOADHMBBAF(this AFKDMDMGOAJ OJONEPKHCFD, FPDPCLKGMJF DPHKIJKNJMH)
	{
		FPDPCLKGMJF value = DPHKIJKNJMH;
		if (value == FPDPCLKGMJF.Auto)
		{
			bool flag = DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzGame);
			bool flag2 = DMAIBPDOCDD.NCNAIGCOEIB != null;
			if (flag)
			{
				if (!FDIIKCGIMFI.TryGetValue(OJONEPKHCFD, out value))
				{
					value = FPDPCLKGMJF.Auto;
					foreach (KeyValuePair<FPDPCLKGMJF, GGIHFEKIBIG> item in MJLKBOOHIBN)
					{
						if (item.Value.DMJLOACCBPO(OJONEPKHCFD))
						{
							value = item.Key;
							break;
						}
					}
					switch (value)
					{
					case FPDPCLKGMJF.Slg:
						value = FPDPCLKGMJF.DarkZone;
						break;
					case FPDPCLKGMJF.Auto:
						value = FPDPCLKGMJF.Main;
						break;
					}
					FDIIKCGIMFI.set_Item(OJONEPKHCFD, value);
				}
			}
			else if (flag2)
			{
				value = FPDPCLKGMJF.Auto;
				foreach (KeyValuePair<FPDPCLKGMJF, GGIHFEKIBIG> item2 in MJLKBOOHIBN)
				{
					if (item2.Value.DMJLOACCBPO(OJONEPKHCFD))
					{
						value = item2.Key;
						break;
					}
				}
			}
			else
			{
				value = FPDPCLKGMJF.Main;
			}
		}
		return value;
	}
}
