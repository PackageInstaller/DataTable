using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using LogEngine;
using UnityEngine;

public class CCPPHOGIHJP : IHHBMCADHEK
{
	[CompilerGenerated]
	private sealed class FOAOPIEJOAH
	{
		public uint _nextRoomId;

		public CCPPHOGIHJP _003C_003E4__this;

		public FOAOPIEJOAH()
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

		internal void DGMMOPLGDIK()
		{
			_003C_003E4__this.CHNDOGIALKA = false;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GGGKOKBOFLH(_nextRoomId, MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH, null, FEALILACDIL: true);
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyForceCloseDoor, null, _003C_003E4__this.BADOOEGGGPL);
		}
	}

	[CompilerGenerated]
	private sealed class EIHPELKLNCP
	{
		public bool passedDoor;

		public uint _startRoomId;

		public uint _nextRoomId;

		public CCPPHOGIHJP _003C_003E4__this;

		public EIHPELKLNCP()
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

		internal void FAGBHIFIOHG()
		{
			_003C_003E4__this.CHNDOGIALKA = false;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GGGKOKBOFLH(passedDoor ? _startRoomId : _nextRoomId, MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
		}
	}

	public uint BADOOEGGGPL;

	private OOCMCAKJEOO FLEOEJKEGDC;

	[CompilerGenerated]
	private IMDMKIDNBDE MABKJLLPANK__BackingField;

	[CompilerGenerated]
	private KIFAHDCJPML OEDCOPMPGLF__BackingField;

	public bool HOMNIILCPIK;

	private bool COGAKKHKKHJ;

	private uint FPAEOBGMEJE;

	private uint GIGHBJDICDN;

	private bool DGFKBAMBAAI;

	private bool HJDDPNIMOBK;

	private bool MJNACIBNAMA;

	private float IPEFJJDLAFH;

	private float CEBKMDDIJJK;

	private bool DLBKCNLBIIG;

	public bool PCBPJHILJJL;

	private bool CHNDOGIALKA;

	public IMDMKIDNBDE JBDHJHKJGDI
	{
		[CompilerGenerated]
		get
		{
			return MABKJLLPANK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MABKJLLPANK__BackingField = value;
		}
	}

	public KIFAHDCJPML JNDFOMBONDE
	{
		[CompilerGenerated]
		get
		{
			return OEDCOPMPGLF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OEDCOPMPGLF__BackingField = value;
		}
	}

	private void OIJBLFNACCK()
	{
		if (MJNACIBNAMA && DGFKBAMBAAI && HJDDPNIMOBK)
		{
			IACIAAKGOLJ();
		}
	}

	public void DIMJCGEOLIH()
	{
		if ((FLEOEJKEGDC.EBCDNLHHEFJ && BNBIEELLEML.MOKABIGGLDM) || PCBPJHILJJL)
		{
			PJGMCHGLMAD();
		}
	}

	public void MHEEICBDOEE()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NGDOHCBPJHH -= NGDOHCBPJHH;
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DFinalEnd, FCHAJKKBIJB);
	}

	[CompilerGenerated]
	private void PJJMAABLNOH(bool POEAIMAHOFG)
	{
		IPEFJJDLAFH = 0f;
		if (!POEAIMAHOFG)
		{
			IACIAAKGOLJ();
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyForceOpenDoor, null, BADOOEGGGPL);
	}

	private void FENCKBMCBJM()
	{
		if ((FLEOEJKEGDC.JBOMIDILOMG != PJGBHLNFILI.Open && FLEOEJKEGDC.JBOMIDILOMG != PJGBHLNFILI.Waiting) || PCBPJHILJJL)
		{
			return;
		}
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ();
		if (!(gameObject == null))
		{
			Vector3 position = gameObject.transform.position;
			Vector3 vector = GCOOLHFBGDC().transform.position - position;
			float num = LKPKEOCIFAI.IHMIGPPBMCB.FPBOHBPJEIK;
			if (JNDFOMBONDE.CDLGKICCMHO > (double)Mathf.Epsilon)
			{
				num = (float)JNDFOMBONDE.CDLGKICCMHO;
			}
			if (vector.magnitude >= num && JMMFKIJLKBJ())
			{
				BLPDIPMOJAA();
			}
		}
	}

	[CompilerGenerated]
	private void MOGLDEJHANH()
	{
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC((int)LKPKEOCIFAI.IHMIGPPBMCB.DOCMMFPFNIL));
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
	}

	public virtual void BLPDIPMOJAA()
	{
		if (FLEOEJKEGDC.JBOMIDILOMG == PJGBHLNFILI.Open)
		{
			EIHPELKLNCP CS_0024_003C_003E8__locals8 = new EIHPELKLNCP();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			CS_0024_003C_003E8__locals8.passedDoor = KBLOBOLHAGJ();
			CS_0024_003C_003E8__locals8._startRoomId = FPAEOBGMEJE;
			CS_0024_003C_003E8__locals8._nextRoomId = GIGHBJDICDN;
			CHNDOGIALKA = true;
			FLEOEJKEGDC.IMKDENMJHPD(PJGBHLNFILI.Close, () =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.CHNDOGIALKA = false;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GGGKOKBOFLH(CS_0024_003C_003E8__locals8.passedDoor ? CS_0024_003C_003E8__locals8._startRoomId : CS_0024_003C_003E8__locals8._nextRoomId, MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
			});
		}
		else if (FLEOEJKEGDC.JBOMIDILOMG == PJGBHLNFILI.Waiting)
		{
			FLEOEJKEGDC.IMKDENMJHPD(PJGBHLNFILI.Close);
			CHNDOGIALKA = false;
			uint gIGHBJDICDN = GIGHBJDICDN;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GGGKOKBOFLH(gIGHBJDICDN, MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
		}
		HOMNIILCPIK = false;
		MJNACIBNAMA = false;
		GIGHBJDICDN = 0u;
	}

	public void DEGPFNPAGPP()
	{
		uint num = FLEOEJKEGDC.HLIBNGJOGAG(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
		if (num == 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyForceOpenDoor, null, BADOOEGGGPL);
		}
		else if (FLEOEJKEGDC.JBOMIDILOMG == PJGBHLNFILI.Close)
		{
			FLEOEJKEGDC.IMKDENMJHPD(PJGBHLNFILI.Waiting);
			PCBPJHILJJL = true;
			HOMNIILCPIK = true;
			MJNACIBNAMA = true;
			HJDDPNIMOBK = false;
			DGFKBAMBAAI = false;
			CEBKMDDIJJK = Time.time;
			IPEFJJDLAFH = -1f;
			FPAEOBGMEJE = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
			GIGHBJDICDN = num;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PEFPLNCPHAG(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH, GIGHBJDICDN, (bool POEAIMAHOFG) =>
			{
				IPEFJJDLAFH = 0f;
				if (!POEAIMAHOFG)
				{
					IACIAAKGOLJ();
				}
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyForceOpenDoor, null, BADOOEGGGPL);
			}, PCBPJHILJJL: true);
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyForceOpenDoor, null, BADOOEGGGPL);
		}
	}

	public virtual bool DLIJLAAOKHN()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void IACIAAKGOLJ(bool DGCBJKCMJHE = false)
	{
		MJNACIBNAMA = false;
		FLEOEJKEGDC.IMKDENMJHPD(PJGBHLNFILI.Open);
		if (!DGCBJKCMJHE)
		{
			float num = Time.time - CEBKMDDIJJK;
			LoggerHelper.Info($"进门加载耗时，roomId：{GIGHBJDICDN}，time：{num}");
		}
		else
		{
			LoggerHelper.Info($"进门加载超时，roomId：{GIGHBJDICDN}");
		}
	}

	public void FNMCIBMKENJ(KIFAHDCJPML DKAFGABDJLJ)
	{
		JNDFOMBONDE = DKAFGABDJLJ;
	}

	[CompilerGenerated]
	private void BFKJMKHODKK(bool POEAIMAHOFG)
	{
		IPEFJJDLAFH = 0f;
		if (!POEAIMAHOFG)
		{
			IACIAAKGOLJ();
		}
	}

	public GameObject GCOOLHFBGDC()
	{
		return FLEOEJKEGDC.GBNCDMBLKMC();
	}

	private bool FNAAOKKGGGB(Vector3 OPADFCOKLIM)
	{
		Vector3 position = GCOOLHFBGDC().transform.position;
		Vector3 vector = OPADFCOKLIM - position;
		Vector3 normalized = new Vector3(vector.x, 0f, vector.z).normalized;
		return Vector3.Dot(GCOOLHFBGDC().transform.forward, normalized) > 0f;
	}

	[CompilerGenerated]
	private void JKLLHLPKOFK()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyOpenDoor, null, BADOOEGGGPL);
		FLEOEJKEGDC.JBELLOILEPB(null);
	}

	public virtual bool BGEKJGFPAPK()
	{
		if (FLEOEJKEGDC.JBOMIDILOMG != PJGBHLNFILI.Close && !PCBPJHILJJL)
		{
			return false;
		}
		float MEEPBPJJGMN;
		return HJFIHDFHLNM.JPGGJIDOMLD(GCOOLHFBGDC().transform, JNDFOMBONDE, out MEEPBPJJGMN, DNOPAAGIMCB: true);
	}

	private void FCHAJKKBIJB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (PCBPJHILJJL || (FLEOEJKEGDC.JBOMIDILOMG == PJGBHLNFILI.Open && !HOMNIILCPIK))
		{
			FEFNDCHJNAB();
		}
	}

	public void FEFNDCHJNAB()
	{
		FLEOEJKEGDC.IMKDENMJHPD(PJGBHLNFILI.Close);
		PCBPJHILJJL = false;
		CHNDOGIALKA = false;
		HOMNIILCPIK = false;
		MJNACIBNAMA = false;
		GIGHBJDICDN = 0u;
	}

	public void PFHDCMODIKF(uint FGGOFDJBDKM)
	{
		if (MJNACIBNAMA && GIGHBJDICDN == FGGOFDJBDKM)
		{
			HJDDPNIMOBK = true;
			OIJBLFNACCK();
		}
	}

	public void PLANLOGKJEG()
	{
		if (!PCBPJHILJJL)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyForceCloseDoor, null, BADOOEGGGPL);
			return;
		}
		if (FLEOEJKEGDC.JBOMIDILOMG == PJGBHLNFILI.Open)
		{
			FOAOPIEJOAH CS_0024_003C_003E8__locals5 = new FOAOPIEJOAH();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			CS_0024_003C_003E8__locals5._nextRoomId = GIGHBJDICDN;
			CHNDOGIALKA = true;
			FLEOEJKEGDC.IMKDENMJHPD(PJGBHLNFILI.Close, () =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.CHNDOGIALKA = false;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GGGKOKBOFLH(CS_0024_003C_003E8__locals5._nextRoomId, MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH, null, FEALILACDIL: true);
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyForceCloseDoor, null, CS_0024_003C_003E8__locals5._003C_003E4__this.BADOOEGGGPL);
			});
		}
		else if (FLEOEJKEGDC.JBOMIDILOMG == PJGBHLNFILI.Waiting)
		{
			FLEOEJKEGDC.IMKDENMJHPD(PJGBHLNFILI.Close);
			CHNDOGIALKA = false;
			uint gIGHBJDICDN = GIGHBJDICDN;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GGGKOKBOFLH(gIGHBJDICDN, MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyForceCloseDoor, null, BADOOEGGGPL);
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyForceCloseDoor, null, BADOOEGGGPL);
		}
		PCBPJHILJJL = false;
		HOMNIILCPIK = false;
		MJNACIBNAMA = false;
		GIGHBJDICDN = 0u;
	}

	public virtual List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		if (FLEOEJKEGDC.EBCDNLHHEFJ || PCBPJHILJJL)
		{
			return new List<JJMMCMGCCEC>();
		}
		if (FLEOEJKEGDC.AHEBHOMJNII(out var IFBLHGKEHJJ))
		{
			AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(516L);
			INFPEFNEJMB iNFPEFNEJMB = null;
			iNFPEFNEJMB = ((!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isPartyReviewing) ? Singleton<ELCLECKEIGP>.Instance.JCOMFDOMCBJ : MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ);
			return new List<JJMMCMGCCEC>
			{
				new JJMMCMGCCEC(this, () =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyOpenDoor, null, BADOOEGGGPL);
					FLEOEJKEGDC.JBELLOILEPB(null);
				}, 516u, JPKBLHJDOAI.MEKONCAOKFG(IFBLHGKEHJJ.DDHPKJBACAD), LNMAFCEEAKK.None, string.Format(dataById.KGEGBMIBGFD, iNFPEFNEJMB.NAHEPDAHGII.DJHKCIMONGH))
			};
		}
		uint num = 301u;
		if (BNBIEELLEML.NAFBHCIJFJI.TryGetValue(JNDFOMBONDE.IEFEGJGGKMH, out var value))
		{
			num = value;
		}
		JPKBLHJDOAI gCHCHHOLLNH = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(num, ignoreEmpty: true).JIKLFKMPINJ;
		string text = "";
		uint num2 = FLEOEJKEGDC.HLIBNGJOGAG(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
		NGGBAOMODNK dataById2 = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(num2, ignoreEmpty: true);
		if (dataById2 != null)
		{
			text = dataById2.NAIMIILIFKG.EFBNCCHMFCE;
			text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(gCHCHHOLLNH), text);
		}
		else
		{
			text = HOMJKCMHFCE.OEFJKLGKDEC(810078);
		}
		if (num == 902)
		{
			return new List<JJMMCMGCCEC>
			{
				new JJMMCMGCCEC(this, () =>
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC((int)LKPKEOCIFAI.IHMIGPPBMCB.DOCMMFPFNIL));
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
				}, num, text)
			};
		}
		return new List<JJMMCMGCCEC>
		{
			new JJMMCMGCCEC(this, PJGMCHGLMAD, num, text)
		};
	}

	private void NGDOHCBPJHH(uint FGGOFDJBDKM)
	{
		if (FLEOEJKEGDC.JBOMIDILOMG == PJGBHLNFILI.Open || FLEOEJKEGDC.JBOMIDILOMG == PJGBHLNFILI.Waiting)
		{
			FEFNDCHJNAB();
		}
	}

	public virtual bool FKFCDGLNJPK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void LPLILFBFDLD(uint FGGOFDJBDKM)
	{
		if (MJNACIBNAMA && GIGHBJDICDN == FGGOFDJBDKM)
		{
			DGFKBAMBAAI = true;
			OIJBLFNACCK();
		}
	}

	public uint IJGFCLHOGPL()
	{
		return JNDFOMBONDE?.IEFEGJGGKMH ?? 0;
	}

	public void LKOLLIOIEBI()
	{
		if (HOMNIILCPIK)
		{
			if (MJNACIBNAMA && IPEFJJDLAFH >= 0f)
			{
				IPEFJJDLAFH += Time.deltaTime;
				if ((double)IPEFJJDLAFH >= LKPKEOCIFAI.IHMIGPPBMCB.NLCEJJIFDFF)
				{
					LoggerHelper.Info($"Door: open timeout, doorId:{BADOOEGGGPL}   nextRoomId:{GIGHBJDICDN}   isRangeFurnitureLoaded:{DGFKBAMBAAI}    isAllDoorLoaded:{HJDDPNIMOBK}");
					IACIAAKGOLJ(DGCBJKCMJHE: true);
				}
			}
			FENCKBMCBJM();
		}
		GFACNFJDFOE();
	}

	public CCPPHOGIHJP()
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

	private bool KBLOBOLHAGJ()
	{
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ();
		if (gameObject == null)
		{
			return false;
		}
		return FNAAOKKGGGB(gameObject.transform.position) != COGAKKHKKHJ;
	}

	public virtual void PJGMCHGLMAD()
	{
		if (FLEOEJKEGDC.HLIBNGJOGAG(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH) == 0)
		{
			PDOCNHDPILG.LMNJKPJOPIG(810077);
		}
		else
		{
			DMHKKDLPIBK();
		}
	}

	public virtual void PKBKGFGNFBL(OOCMCAKJEOO FLEOEJKEGDC, IMDMKIDNBDE JBDHJHKJGDI)
	{
		this.FLEOEJKEGDC = FLEOEJKEGDC;
		this.JBDHJHKJGDI = JBDHJHKJGDI;
		BADOOEGGGPL = FLEOEJKEGDC.BADOOEGGGPL;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NGDOHCBPJHH += NGDOHCBPJHH;
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DFinalEnd, FCHAJKKBIJB);
	}

	private bool JMMFKIJLKBJ()
	{
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ();
		if (gameObject == null)
		{
			return false;
		}
		Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
		if (camera == null)
		{
			return false;
		}
		bool flag = FNAAOKKGGGB(gameObject.transform.position);
		bool flag2 = FNAAOKKGGGB(camera.transform.position);
		return flag == flag2;
	}

	private void GFACNFJDFOE()
	{
		if (!PCBPJHILJJL && (FLEOEJKEGDC.JBOMIDILOMG == PJGBHLNFILI.Open || CHNDOGIALKA))
		{
			bool flag = KBLOBOLHAGJ();
			if (flag != DLBKCNLBIIG)
			{
				uint num = FLEOEJKEGDC.HLIBNGJOGAG(FPAEOBGMEJE);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.KDHEPADAPJG(flag ? num : FPAEOBGMEJE, NFOJHCCOJED: true);
			}
			DLBKCNLBIIG = flag;
		}
	}

	public virtual void DMHKKDLPIBK()
	{
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ();
		if (gameObject == null)
		{
			return;
		}
		uint num = FLEOEJKEGDC.HLIBNGJOGAG(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
		if (num == 0 || (FLEOEJKEGDC.JBOMIDILOMG != PJGBHLNFILI.Close && !PCBPJHILJJL))
		{
			return;
		}
		Vector3 position = GCOOLHFBGDC().transform.position;
		Vector3 vector = gameObject.transform.position - position;
		Vector3 normalized = new Vector3(vector.x, 0f, vector.z).normalized;
		Vector3 forward = GCOOLHFBGDC().transform.forward;
		COGAKKHKKHJ = Vector3.Dot(forward, normalized) > 0f;
		if (!PCBPJHILJJL)
		{
			FLEOEJKEGDC.IMKDENMJHPD(PJGBHLNFILI.Waiting);
			CHNDOGIALKA = false;
			HOMNIILCPIK = true;
			DLBKCNLBIIG = false;
			MJNACIBNAMA = true;
			HJDDPNIMOBK = false;
			DGFKBAMBAAI = false;
			CEBKMDDIJJK = Time.time;
			IPEFJJDLAFH = -1f;
			FPAEOBGMEJE = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
			GIGHBJDICDN = num;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PEFPLNCPHAG(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH, GIGHBJDICDN, (bool POEAIMAHOFG) =>
			{
				IPEFJJDLAFH = 0f;
				if (!POEAIMAHOFG)
				{
					IACIAAKGOLJ();
				}
			});
		}
		else
		{
			PCBPJHILJJL = false;
			CHNDOGIALKA = false;
			HOMNIILCPIK = true;
			DLBKCNLBIIG = false;
			FPAEOBGMEJE = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
			GIGHBJDICDN = num;
		}
	}

	public uint ECPJNEDJIEA()
	{
		return BADOOEGGGPL;
	}
}
