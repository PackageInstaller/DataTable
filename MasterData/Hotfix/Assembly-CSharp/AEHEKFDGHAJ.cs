using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;

public class AEHEKFDGHAJ
{
	public enum EOEBEOAGBKO
	{
		None,
		Item,
		Gun,
		Commander
	}

	public class JHGHNGJDPKJ
	{
		public EOEBEOAGBKO PLFCGHGANNE;

		public uint OEIGBOHBJPL;

		public uint LNNPFEIBGOF;

		public uint LIBEDPMDEPG;

		public uint DFFLDLFDINE;

		public uint PLCJHLMJBMK;

		public uint POIKBBHINKK;

		public JHGHNGJDPKJ()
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

	public static bool MELPHINOKPP = false;

	public static string PACHAAOEIKI = "_CameraSetting2_";

	public static bool GKJMJEHIGOB = false;

	public static bool IEOKHJPFLCO = false;

	public static bool OBHHENNEPOF = true;

	public static bool PGFCAPOLKPN = false;

	public static uint CGKPJCMCJLN = 100000u;

	public static bool KIMHHNEBDGA = false;

	public static bool EEFLMMGLLHL = true;

	public static bool ODMMMGHDCGH = false;

	public static List<EBECLEDOBAH> CBBFCDFFNLJ;

	public static bool GKDLGIDEOJD(CPJDEODEMFH PAPJDGEPNMB)
	{
		return true;
	}

	public static int NOHDICMIDDH(CPJDEODEMFH CDIPFANGEPI, int JFDBEBMJNEE = -1, int ILCDJPJKMIA = 0)
	{
		string text = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + PACHAAOEIKI + CDIPFANGEPI;
		if (JFDBEBMJNEE > -1)
		{
			text = text + "_" + JFDBEBMJNEE;
		}
		return GameSettingConfig.GetInt(text, ILCDJPJKMIA);
	}

	public static string BEBKJPFCOII(DJFCOPFGBLA OLINKMKKBIH, uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP >= CGKPJCMCJLN)
		{
			GLMHFKJLMDP -= CGKPJCMCJLN;
		}
		if (GLMHFKJLMDP == 0)
		{
			GLMHFKJLMDP = ((Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.FNECFFMCLPM == CKAPHICAFCE.Female) ? 1u : 2u);
		}
		if (GLMHFKJLMDP != 0)
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.LCBCLIDCLPO.GetDataById(GLMHFKJLMDP)?.LJEJOEMNIPO;
			if (repeatedField != null)
			{
				for (int i = 0; i < repeatedField.Count; i++)
				{
					GNJFKGCMHJF dataById = LKPKEOCIFAI.BBNOOFOJBBG.GetDataById(repeatedField[i]);
					if (dataById.CHBBOLGJAGF == (uint)OLINKMKKBIH)
					{
						return dataById.HJANMMINPGN;
					}
				}
			}
		}
		return "Icon_Lobby_Selfie_Idle";
	}

	public static List<JHGHNGJDPKJ> LHDNCEJGNGD(uint AHOFFEDENCI)
	{
		List<JHGHNGJDPKJ> list = new List<JHGHNGJDPKJ>();
		ALOHBCMAJFB dataById = LKPKEOCIFAI.ENIGMJBICON.GetDataById(AHOFFEDENCI);
		if (dataById == null)
		{
			return list;
		}
		for (int i = 0; i < dataById.FFLFBIJDGMO.Count; i++)
		{
			JHGHNGJDPKJ jHGHNGJDPKJ = new JHGHNGJDPKJ();
			jHGHNGJDPKJ.PLFCGHGANNE = EOEBEOAGBKO.Item;
			jHGHNGJDPKJ.OEIGBOHBJPL = dataById.FFLFBIJDGMO[i];
			list.Add(jHGHNGJDPKJ);
		}
		if (dataById.ILDINNNMKMA.Count == dataById.LJIAIPECFGL.Count && dataById.ILDINNNMKMA.Count == dataById.MHAPHFCOJCB.Count)
		{
			for (int j = 0; j < dataById.ILDINNNMKMA.Count; j++)
			{
				JHGHNGJDPKJ jHGHNGJDPKJ2 = new JHGHNGJDPKJ();
				jHGHNGJDPKJ2.PLFCGHGANNE = EOEBEOAGBKO.Gun;
				jHGHNGJDPKJ2.LNNPFEIBGOF = dataById.ILDINNNMKMA[j];
				if (dataById.LJIAIPECFGL[j] != 0)
				{
					jHGHNGJDPKJ2.LIBEDPMDEPG = dataById.LJIAIPECFGL[j];
				}
				else if (dataById.MHAPHFCOJCB[j] != 0)
				{
					jHGHNGJDPKJ2.DFFLDLFDINE = dataById.MHAPHFCOJCB[j];
				}
				list.Add(jHGHNGJDPKJ2);
			}
		}
		JHGHNGJDPKJ jHGHNGJDPKJ3 = new JHGHNGJDPKJ();
		jHGHNGJDPKJ3.PLFCGHGANNE = EOEBEOAGBKO.Commander;
		if (dataById.CGCLPCPBEOF != 0)
		{
			jHGHNGJDPKJ3.PLCJHLMJBMK = dataById.CGCLPCPBEOF;
		}
		else if (dataById.NGJBFHDOCNJ != 0)
		{
			jHGHNGJDPKJ3.POIKBBHINKK = dataById.NGJBFHDOCNJ;
		}
		list.Add(jHGHNGJDPKJ3);
		return list;
	}

	public static string DNCICENOGNN(PNNGEHPGCCC EKKHGACDHMG)
	{
		return EKKHGACDHMG switch
		{
			PNNGEHPGCCC.Default => "Icon_Lobby_Selfie_Idle", 
			PNNGEHPGCCC.LongIdle => "Icon_Lobby_Selfie_Longidle", 
			PNNGEHPGCCC.Sit => "Icon_Lobby_Selfie_Sit", 
			PNNGEHPGCCC.Kneel => "Icon_Lobby_Selfie_Kneel", 
			PNNGEHPGCCC.Lie => "Icon_Lobby_Selfie_Lie", 
			PNNGEHPGCCC.Pose1 => "Icon_Lobby_Selfie_Pose1", 
			PNNGEHPGCCC.Pose2 => "Icon_Lobby_Selfie_Pose2", 
			PNNGEHPGCCC.Pose3 => "Icon_Lobby_Selfie_Pose3", 
			PNNGEHPGCCC.Pose4 => "Icon_Lobby_Selfie_Pose4", 
			PNNGEHPGCCC.Pose5 => "Icon_Lobby_Selfie_Pose5", 
			PNNGEHPGCCC.Pose6 => "Icon_Lobby_Selfie_Pose6", 
			_ => "Icon_Lobby_Selfie_Idle", 
		};
	}

	public static void LPGHBBNLIFA()
	{
		BNBIEELLEML.MOKABIGGLDM = false;
		if (CBBFCDFFNLJ == null)
		{
			CBBFCDFFNLJ = new List<EBECLEDOBAH>();
			bool cPFDFBDLDFF = NOHDICMIDDH(CPJDEODEMFH.LookAtCamera) != 0;
			bool cPFDFBDLDFF2 = NOHDICMIDDH(CPJDEODEMFH.HideCommander) != 0;
			bool cPFDFBDLDFF3 = NOHDICMIDDH(CPJDEODEMFH.HideCommander) != 0;
			bool cPFDFBDLDFF4 = NOHDICMIDDH(CPJDEODEMFH.LookAtCommander, -1, 1) != 0;
			bool cPFDFBDLDFF5 = NOHDICMIDDH(CPJDEODEMFH.DepthOfField) != 0;
			int oMCENHKINID = NOHDICMIDDH(CPJDEODEMFH.DepthOfField, 0, (int)LKPKEOCIFAI.LLAIJLKNGLN.BJLOJKENODA);
			int oMCENHKINID2 = NOHDICMIDDH(CPJDEODEMFH.DepthOfField, 1, 50);
			bool cPFDFBDLDFF6 = NOHDICMIDDH(CPJDEODEMFH.Dispersion) != 0;
			bool cPFDFBDLDFF7 = NOHDICMIDDH(CPJDEODEMFH.DarkCorner) != 0;
			CBBFCDFFNLJ.Add(new EBECLEDOBAH
			{
				GOLAOIABNFD = HOMJKCMHFCE.OEFJKLGKDEC(802602),
				LKBAJNMAFDE = new List<HANBDHEDOIM>
				{
					new HANBDHEDOIM
					{
						MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802606),
						CPFDFBDLDFF = cPFDFBDLDFF,
						CMCBGNBKMDB = CPJDEODEMFH.LookAtCamera
					},
					new HANBDHEDOIM
					{
						MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802607),
						CPFDFBDLDFF = cPFDFBDLDFF2,
						CMCBGNBKMDB = CPJDEODEMFH.HideCommander
					},
					new HANBDHEDOIM
					{
						MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802608),
						CPFDFBDLDFF = cPFDFBDLDFF3,
						CMCBGNBKMDB = CPJDEODEMFH.HideGuns
					},
					new HANBDHEDOIM
					{
						MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802640),
						CPFDFBDLDFF = cPFDFBDLDFF4,
						CMCBGNBKMDB = CPJDEODEMFH.LookAtCommander
					}
				}
			});
			CBBFCDFFNLJ.Add(new EBECLEDOBAH
			{
				GOLAOIABNFD = HOMJKCMHFCE.OEFJKLGKDEC(802604),
				LKBAJNMAFDE = new List<HANBDHEDOIM>
				{
					new HANBDHEDOIM
					{
						MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802637),
						CPFDFBDLDFF = cPFDFBDLDFF5,
						CMCBGNBKMDB = CPJDEODEMFH.DepthOfField,
						KMLDPOFBAGJ = new List<ICLJCJOMKOF>
						{
							new ICLJCJOMKOF
							{
								MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802634),
								OMCENHKINID = oMCENHKINID
							},
							new ICLJCJOMKOF
							{
								MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802635),
								OMCENHKINID = oMCENHKINID2
							}
						}
					},
					new HANBDHEDOIM
					{
						MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802621),
						CPFDFBDLDFF = cPFDFBDLDFF6,
						CMCBGNBKMDB = CPJDEODEMFH.Dispersion,
						KMLDPOFBAGJ = new List<ICLJCJOMKOF>
						{
							new ICLJCJOMKOF
							{
								MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802641),
								OMCENHKINID = NOHDICMIDDH(CPJDEODEMFH.Dispersion, 0, 50)
							}
						}
					},
					new HANBDHEDOIM
					{
						MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802619),
						CPFDFBDLDFF = cPFDFBDLDFF7,
						CMCBGNBKMDB = CPJDEODEMFH.DarkCorner,
						KMLDPOFBAGJ = new List<ICLJCJOMKOF>
						{
							new ICLJCJOMKOF
							{
								MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802641),
								OMCENHKINID = NOHDICMIDDH(CPJDEODEMFH.DarkCorner, 0, 50)
							},
							new ICLJCJOMKOF
							{
								MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802645),
								OMCENHKINID = NOHDICMIDDH(CPJDEODEMFH.DarkCorner, 1)
							}
						}
					},
					new HANBDHEDOIM
					{
						MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802620),
						CPFDFBDLDFF = (NOHDICMIDDH(CPJDEODEMFH.BloomExt) != 0),
						CMCBGNBKMDB = CPJDEODEMFH.BloomExt,
						KMLDPOFBAGJ = new List<ICLJCJOMKOF>
						{
							new ICLJCJOMKOF
							{
								MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802641),
								OMCENHKINID = NOHDICMIDDH(CPJDEODEMFH.BloomExt, 0, 50)
							}
						}
					},
					new HANBDHEDOIM
					{
						MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802622),
						CPFDFBDLDFF = (NOHDICMIDDH(CPJDEODEMFH.Stripe) != 0),
						CMCBGNBKMDB = CPJDEODEMFH.Stripe,
						KMLDPOFBAGJ = new List<ICLJCJOMKOF>
						{
							new ICLJCJOMKOF
							{
								MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802642),
								OMCENHKINID = NOHDICMIDDH(CPJDEODEMFH.Stripe, 0, 50)
							}
						}
					},
					new HANBDHEDOIM
					{
						MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802623),
						CPFDFBDLDFF = (NOHDICMIDDH(CPJDEODEMFH.FilmGrain) != 0),
						CMCBGNBKMDB = CPJDEODEMFH.FilmGrain,
						KMLDPOFBAGJ = new List<ICLJCJOMKOF>
						{
							new ICLJCJOMKOF
							{
								MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802641),
								OMCENHKINID = NOHDICMIDDH(CPJDEODEMFH.FilmGrain, 0, 50)
							}
						}
					},
					new HANBDHEDOIM
					{
						MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802644),
						CPFDFBDLDFF = (NOHDICMIDDH(CPJDEODEMFH.ColorAdjustments) != 0),
						CMCBGNBKMDB = CPJDEODEMFH.ColorAdjustments,
						KMLDPOFBAGJ = new List<ICLJCJOMKOF>
						{
							new ICLJCJOMKOF
							{
								MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(802641),
								OMCENHKINID = NOHDICMIDDH(CPJDEODEMFH.ColorAdjustments, 0, 50)
							}
						}
					}
				}
			});
		}
		for (int i = 0; i < CBBFCDFFNLJ.Count; i++)
		{
			for (int j = 0; j < CBBFCDFFNLJ.get_Item(i).LKBAJNMAFDE.Count; j++)
			{
				if (GKDLGIDEOJD(CBBFCDFFNLJ.get_Item(i).LKBAJNMAFDE.get_Item(j).CMCBGNBKMDB))
				{
					CONMJOFBEAC(CBBFCDFFNLJ.get_Item(i).LKBAJNMAFDE.get_Item(j));
				}
			}
		}
	}

	public static void FEJJDNKLDPN(bool NMBFAHLNFFF)
	{
		foreach (KeyValuePair<uint, List<GPDCPOHFKPD>> item in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OLAKIHFDNGD())
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				if (item.Value.get_Item(i) != null && item.Value.get_Item(i).LLJMDMEOLKJ != null)
				{
					item.Value.get_Item(i).FEJJDNKLDPN(NMBFAHLNFFF);
				}
			}
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FEJJDNKLDPN(NMBFAHLNFFF);
	}

	private static float FLNIJNDNEFC(Transform IEELGIJIDAL)
	{
		if (Physics.Raycast(IEELGIJIDAL.position, IEELGIJIDAL.forward, out var hitInfo))
		{
			return hitInfo.distance;
		}
		return -1f;
	}

	public static void JFIELAPADML(bool DICPHPJDOLI)
	{
		foreach (KeyValuePair<uint, List<GPDCPOHFKPD>> item in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OLAKIHFDNGD())
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				if (item.Value.get_Item(i) != null && item.Value.get_Item(i).LLJMDMEOLKJ != null)
				{
					item.Value.get_Item(i).DNJCAEKDOLJ(DICPHPJDOLI);
				}
			}
		}
	}

	public static void FGCPFBCNLFC()
	{
		GKJMJEHIGOB = false;
		OBHHENNEPOF = true;
		KIMHHNEBDGA = false;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.PGCDLCCLEJP(DJNBBCOAHGC: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.MAHIJFAKIAC()?.MGOOLJEMBGG();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.MAHIJFAKIAC()?.IMOBCLPONBH();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.MAHIJFAKIAC()?.FCHMLKJBNBE(DMJKOKHDICF.None);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FPAHJNMANEB();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.DHFGAIJLBJJ();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.NAPGBCPLJIK(DOPNDNCHIAB: true);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ResetLeaveState, null, null);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.IMOBCLPONBH();
		LLAIMHIBMGD.GOKKALAPJJJ(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.EJMHAJEAJJK.transform, NMBFAHLNFFF: true);
		JFIELAPADML(DICPHPJDOLI: true);
		BOOPBKPHOMA.IMEHFOJFKKB.BHAEOCEKPLG();
		BNBIEELLEML.MOKABIGGLDM = true;
		EEFLMMGLLHL = true;
	}

	public static void LOADLHBCBPD(Image PAAGKCEAOCH, DJFCOPFGBLA OLINKMKKBIH, PNNGEHPGCCC EKKHGACDHMG, uint GLMHFKJLMDP)
	{
		if (OLINKMKKBIH == DJFCOPFGBLA.None && EKKHGACDHMG == PNNGEHPGCCC.None)
		{
			PAAGKCEAOCH.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		PAAGKCEAOCH.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (GLMHFKJLMDP >= CGKPJCMCJLN)
		{
			GLMHFKJLMDP -= CGKPJCMCJLN;
		}
		if (GLMHFKJLMDP == 0)
		{
			GLMHFKJLMDP = ((Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.FNECFFMCLPM == CKAPHICAFCE.Female) ? 1u : 2u);
		}
		if (GLMHFKJLMDP == 0)
		{
			return;
		}
		if (OLINKMKKBIH != DJFCOPFGBLA.None)
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.LCBCLIDCLPO.GetDataById(GLMHFKJLMDP)?.LJEJOEMNIPO;
			if (repeatedField == null)
			{
				return;
			}
			for (int i = 0; i < repeatedField.Count; i++)
			{
				GNJFKGCMHJF dataById = LKPKEOCIFAI.BBNOOFOJBBG.GetDataById(repeatedField[i]);
				if (dataById.CHBBOLGJAGF == (uint)OLINKMKKBIH)
				{
					PAAGKCEAOCH.sprite = APCFNMEIDEM.CHLEICNMGCA(dataById.HJANMMINPGN);
					break;
				}
			}
			return;
		}
		RepeatedField<uint> repeatedField2 = LKPKEOCIFAI.EDHKBAFKBDH.GetDataById(GLMHFKJLMDP)?.LJEJOEMNIPO;
		if (repeatedField2 == null)
		{
			return;
		}
		for (int j = 0; j < repeatedField2.Count; j++)
		{
			CAMFFFOKGEH dataById2 = LKPKEOCIFAI.MMEGANCKLLC.GetDataById(repeatedField2[j]);
			if (dataById2.KGJAJFPHMLP == (uint)EKKHGACDHMG)
			{
				PAAGKCEAOCH.sprite = APCFNMEIDEM.CHLEICNMGCA(dataById2.HJANMMINPGN);
				break;
			}
		}
	}

	public AEHEKFDGHAJ()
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

	public static void CONMJOFBEAC(HANBDHEDOIM GIBLFBDAPGF)
	{
		switch (GIBLFBDAPGF.CMCBGNBKMDB)
		{
		case CPJDEODEMFH.LookAtCamera:
			GKJMJEHIGOB = GIBLFBDAPGF.CPFDFBDLDFF;
			if (!GKJMJEHIGOB)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.PGCDLCCLEJP(DJNBBCOAHGC: false);
			}
			break;
		case CPJDEODEMFH.HideCommander:
			IEOKHJPFLCO = GIBLFBDAPGF.CPFDFBDLDFF;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(!GIBLFBDAPGF.CPFDFBDLDFF);
			break;
		case CPJDEODEMFH.HideGuns:
			PGFCAPOLKPN = GIBLFBDAPGF.CPFDFBDLDFF;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(!GIBLFBDAPGF.CPFDFBDLDFF);
			break;
		case CPJDEODEMFH.LookAtCommander:
			OBHHENNEPOF = GIBLFBDAPGF.CPFDFBDLDFF;
			JFIELAPADML(GIBLFBDAPGF.CPFDFBDLDFF);
			break;
		case CPJDEODEMFH.DepthOfField:
		{
			bool flag = BOOPBKPHOMA.IMEHFOJFKKB.OMFOELFNAKP();
			BOOPBKPHOMA.IMEHFOJFKKB.FPJPKINIHMO(GIBLFBDAPGF.CPFDFBDLDFF);
			if (GIBLFBDAPGF.CPFDFBDLDFF)
			{
				if (!flag && MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr != null)
				{
					float num = FLNIJNDNEFC(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform);
					GIBLFBDAPGF.KMLDPOFBAGJ.get_Item(0).OMCENHKINID = Mathf.RoundToInt(num / (float)LKPKEOCIFAI.LLAIJLKNGLN.ACHEIFFFJGA * 100f);
				}
				int oMCENHKINID = GIBLFBDAPGF.KMLDPOFBAGJ.get_Item(0).OMCENHKINID;
				int oMCENHKINID2 = GIBLFBDAPGF.KMLDPOFBAGJ.get_Item(1).OMCENHKINID;
				float mEEPBPJJGMN = (float)(LKPKEOCIFAI.LLAIJLKNGLN.ACHEIFFFJGA * oMCENHKINID) / 100f;
				float kKLLNAOJDIL = (float)(LKPKEOCIFAI.LLAIJLKNGLN.CNEEBFBBAPN * oMCENHKINID2) / 100f;
				BOOPBKPHOMA.IMEHFOJFKKB.OHBONBGGJNK(mEEPBPJJGMN, kKLLNAOJDIL);
			}
			break;
		}
		case CPJDEODEMFH.Dispersion:
			BOOPBKPHOMA.IMEHFOJFKKB.IEOJLIHHJEM(GIBLFBDAPGF.CPFDFBDLDFF);
			if (GIBLFBDAPGF.CPFDFBDLDFF)
			{
				float bHCGKACPHII6 = (float)GIBLFBDAPGF.KMLDPOFBAGJ.get_Item(0).OMCENHKINID / 100f;
				BOOPBKPHOMA.IMEHFOJFKKB.BDAEEFLDCAG(bHCGKACPHII6);
			}
			break;
		case CPJDEODEMFH.DarkCorner:
			BOOPBKPHOMA.IMEHFOJFKKB.MBIKGNMEGIP(GIBLFBDAPGF.CPFDFBDLDFF);
			if (GIBLFBDAPGF.CPFDFBDLDFF)
			{
				int oMCENHKINID3 = GIBLFBDAPGF.KMLDPOFBAGJ.get_Item(0).OMCENHKINID;
				int oMCENHKINID4 = GIBLFBDAPGF.KMLDPOFBAGJ.get_Item(1).OMCENHKINID;
				float bHCGKACPHII5 = (float)oMCENHKINID3 / 100f;
				float gIANBBJADPH = (float)oMCENHKINID4 / 100f;
				BOOPBKPHOMA.IMEHFOJFKKB.ABDLGNBAOPL(bHCGKACPHII5);
				BOOPBKPHOMA.IMEHFOJFKKB.BFOPNCDDOBH(gIANBBJADPH);
			}
			break;
		case CPJDEODEMFH.FilmGrain:
			BOOPBKPHOMA.IMEHFOJFKKB.HCALJFJMEFH(GIBLFBDAPGF.CPFDFBDLDFF);
			if (GIBLFBDAPGF.CPFDFBDLDFF)
			{
				float bHCGKACPHII4 = (float)GIBLFBDAPGF.KMLDPOFBAGJ.get_Item(0).OMCENHKINID / 100f;
				BOOPBKPHOMA.IMEHFOJFKKB.EKDDBLKBLKE(bHCGKACPHII4);
			}
			break;
		case CPJDEODEMFH.BloomExt:
			BOOPBKPHOMA.IMEHFOJFKKB.BFJKDKNDIEH(GIBLFBDAPGF.CPFDFBDLDFF);
			if (GIBLFBDAPGF.CPFDFBDLDFF)
			{
				float bHCGKACPHII3 = (float)GIBLFBDAPGF.KMLDPOFBAGJ.get_Item(0).OMCENHKINID / 100f;
				BOOPBKPHOMA.IMEHFOJFKKB.KGKNDKCDBCC(bHCGKACPHII3);
			}
			break;
		case CPJDEODEMFH.Stripe:
			BOOPBKPHOMA.IMEHFOJFKKB.CFMNONHDHEO(GIBLFBDAPGF.CPFDFBDLDFF);
			if (GIBLFBDAPGF.CPFDFBDLDFF)
			{
				float bHCGKACPHII2 = (float)GIBLFBDAPGF.KMLDPOFBAGJ.get_Item(0).OMCENHKINID / 100f;
				BOOPBKPHOMA.IMEHFOJFKKB.LAGECEEMNKN(bHCGKACPHII2);
			}
			break;
		case CPJDEODEMFH.ColorAdjustments:
			BOOPBKPHOMA.IMEHFOJFKKB.IGHAAEEOOPE(GIBLFBDAPGF.CPFDFBDLDFF);
			if (GIBLFBDAPGF.CPFDFBDLDFF)
			{
				float bHCGKACPHII = (float)GIBLFBDAPGF.KMLDPOFBAGJ.get_Item(0).OMCENHKINID / 100f * (float)LKPKEOCIFAI.LLAIJLKNGLN.JOKDNJGLEEI;
				BOOPBKPHOMA.IMEHFOJFKKB.KHEHFCGDCFA(bHCGKACPHII);
			}
			break;
		}
	}

	public static void ACEMNNMHIFI(CPJDEODEMFH CDIPFANGEPI, int IMBDBDFDNLH, int JFDBEBMJNEE = -1)
	{
		string text = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + PACHAAOEIKI + CDIPFANGEPI;
		if (JFDBEBMJNEE > -1)
		{
			text = text + "_" + JFDBEBMJNEE;
		}
		GameSettingConfig.SetInt(text, IMBDBDFDNLH);
	}
}
