using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;

public class EAEIMPLJCEI : KODADNOCELN
{
	private List<GameObject> LNBHOCKLNEC = new List<GameObject>();

	private Dictionary<string, GameObject> IFJOGHGIGEO = new Dictionary<string, GameObject>();

	private GameObject BAFHIFNOPCK;

	private KOALNCOOKKG OBOBCIOJNHN;

	private static string CMBDHDINKKF = "_Environment/Lobby01/Lobby_02_Playroom/_Interaction/Lobby_Playroom_GameMachineA/Lobby_Playroom_GameMachineA_02_LOD0";

	private string GHALCKKENEA = "Lobby_Playroom_GameMachineA_On";

	private List<string> KACLNNJJNAE = new List<string>();

	private Transform GMLPFICJFFN;

	private Transform PKJEDHKBBFM;

	private GameObject OEHEOMLDKPA;

	private AJKNCHEJGEA ALMKHGDPLEL;

	[CompilerGenerated]
	private void EOGKINOJCNG(object BPNAMLNEDMJ)
	{
		EEJNCLBFDBK();
	}

	private void ONLDEJINHBA(string IPHKEPIABKB)
	{
		if (BAFHIFNOPCK != null)
		{
			BAFHIFNOPCK.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		if (!IFJOGHGIGEO.TryGetValue(IPHKEPIABKB, out var value))
		{
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.OLEMALPNOHM(IPHKEPIABKB);
			LNBHOCKLNEC.Add(gameObject);
			value = UnityEngine.Object.Instantiate(gameObject, GMLPFICJFFN);
			IFJOGHGIGEO.Add(IPHKEPIABKB, value);
		}
		BAFHIFNOPCK = value;
		BAFHIFNOPCK.JMHGAPHAOEO(ECACABAAFDJ: true);
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(41315u, GKJHCMPKFCH);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.UpdateFurniture, FGIFJLHKNOM);
		Singleton<MessageSystemEx>.Instance.AddListener(41605u, EDKMBDAEDLD);
	}

	public unsafe override void PJGMCHGLMAD()
	{
		Singleton<BNBBMLJDNKF>.Instance.DILCMLDDIIE = JNDFOMBONDE;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMiniGameEnterPanel, FCPGFIFHLFO, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, () =>
		{
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0004: Stack underflow*/ <= (int)(*(short*)5))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000b: Unknown opcode: 0x77*/;
		});
	}

	private void GKJHCMPKFCH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = Convert.ToUInt32(DKMPBDOFJNA.NGKDJOAJPGD);
		FOKECMLFFPN dataById = LKPKEOCIFAI.EBCBHEGHOFC.GetDataById(num);
		ONLDEJINHBA(dataById.CJOHKKALNCN);
	}

	public override List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		List<uint> list = BNBIEELLEML.DEPBNNPGCDC(JNDFOMBONDE);
		if (list.Count <= 0)
		{
			return new List<JJMMCMGCCEC>();
		}
		if (list.IndexOf(912u) > -1)
		{
			return new List<JJMMCMGCCEC>
			{
				new JJMMCMGCCEC(this, () =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
				}, 912u)
			};
		}
		return new List<JJMMCMGCCEC>
		{
			new JJMMCMGCCEC(this, PJGMCHGLMAD, 602u)
		};
	}

	private void DNKFPJHLPMB()
	{
		if (!JKFOMDOOEEJ.FGHPJNKLJLD)
		{
			return;
		}
		KACLNNJJNAE.Clear();
		if (Singleton<BFCFEOIOHLE>.Instance.OEHKBFHLGKG != 0)
		{
			FOKECMLFFPN dataById = LKPKEOCIFAI.EBCBHEGHOFC.GetDataById(Singleton<BFCFEOIOHLE>.Instance.OEHKBFHLGKG);
			KACLNNJJNAE.Add(dataById.CJOHKKALNCN);
		}
		else
		{
			KACLNNJJNAE.Add(GHALCKKENEA);
			for (int i = 0; i < Singleton<BFCFEOIOHLE>.Instance.FIFGAJNPBNC.Count; i++)
			{
				BNKLMFHDFIM bNKLMFHDFIM = Singleton<BFCFEOIOHLE>.Instance.FIFGAJNPBNC.get_Item(i);
				if (bNKLMFHDFIM.GKOCPPCFGLO.IDHNKHMOEHN)
				{
					FOKECMLFFPN dataById2 = LKPKEOCIFAI.EBCBHEGHOFC.GetDataById(bNKLMFHDFIM.BJHIGAPDGBP);
					KACLNNJJNAE.Add(dataById2.CJOHKKALNCN);
				}
			}
		}
		int index = UnityEngine.Random.Range(0, KACLNNJJNAE.Count);
		string iPHKEPIABKB = KACLNNJJNAE.get_Item(index);
		ONLDEJINHBA(iPHKEPIABKB);
		EEJNCLBFDBK();
	}

	public override void OONPKLNIDAK()
	{
		base.OONPKLNIDAK();
		MODICEEOPPK();
		for (int i = 0; i < LNBHOCKLNEC.Count; i++)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(LNBHOCKLNEC.get_Item(i));
		}
	}

	public override void AJDJGIBPJBJ()
	{
		base.AJDJGIBPJBJ();
		BKLNOBHICGJ();
		GMLPFICJFFN = GCOOLHFBGDC().gameObject.transform;
		OBOBCIOJNHN = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(10202u);
		if (OBOBCIOJNHN != null)
		{
			PKJEDHKBBFM = OBOBCIOJNHN.GBNCDMBLKMC().gameObject.transform;
		}
		DNKFPJHLPMB();
	}

	private void FGIFJLHKNOM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (FCPGFIFHLFO == (uint)DKMPBDOFJNA.NGKDJOAJPGD)
		{
			Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(JKFOMDOOEEJ.FCPGFIFHLFO);
			DNKFPJHLPMB();
		}
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(41315u, GKJHCMPKFCH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.UpdateFurniture, FGIFJLHKNOM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41605u, EDKMBDAEDLD);
	}

	private void EEJNCLBFDBK()
	{
		if (OBOBCIOJNHN == null)
		{
			OBOBCIOJNHN = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(10202u);
		}
		if (OBOBCIOJNHN == null)
		{
			ALMKHGDPLEL?.OFCHJEBIIKP();
			ALMKHGDPLEL = null;
			ALMKHGDPLEL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPNAMLNEDMJ) =>
			{
				EEJNCLBFDBK();
			});
			return;
		}
		PKJEDHKBBFM = OBOBCIOJNHN.GBNCDMBLKMC().gameObject.transform.Find("Lobby_Playroom_GameMachineA_02_LOD0");
		if (PKJEDHKBBFM != null && OEHEOMLDKPA == null)
		{
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.OLEMALPNOHM(GHALCKKENEA);
			LNBHOCKLNEC.Add(gameObject);
			OEHEOMLDKPA = UnityEngine.Object.Instantiate(gameObject, PKJEDHKBBFM);
		}
	}

	[CompilerGenerated]
	private void JLBEGIFODDJ()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
	}

	private void EDKMBDAEDLD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.EJMHAJEAJJK.JMHGAPHAOEO(ECACABAAFDJ: true);
	}
}
