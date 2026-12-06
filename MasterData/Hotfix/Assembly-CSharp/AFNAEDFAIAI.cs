using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;

public class AFNAEDFAIAI : PNIJFNJEHDI
{
	[CompilerGenerated]
	private sealed class DOHDBGABEPF
	{
		public AFNAEDFAIAI _003C_003E4__this;

		public uint roomId;

		public DOHDBGABEPF()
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

		internal void KPAFCPLHNPO(bool refresh)
		{
			if (refresh)
			{
				_003C_003E4__this.FDFGGHPEJGN(roomId);
			}
		}
	}

	[CompilerGenerated]
	private sealed class HIGNMPKKEHD : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public uint roomId;

		public AFNAEDFAIAI _003C_003E4__this;

		private List<KOALNCOOKKG>.Enumerator _003C_003E7__wrap1;

		private KOALNCOOKKG _003CfurnitureEntity_003E5__3;

		private IEnumerator<uint> _003C_003E7__wrap3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE7*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE7*/;
			}
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if ((uint)(num - -4) > 1u && num != 1)
			{
				return;
			}
			try
			{
				if (num != -4 && num != 1)
				{
					return;
				}
				try
				{
				}
				finally
				{
					LPPHLEGPGFA();
				}
			}
			finally
			{
				CFLOAMBEKHM();
			}
		}

		[DebuggerHidden]
		public HIGNMPKKEHD(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		private void LPPHLEGPGFA()
		{
			_003C_003E1__state = -3;
			if (_003C_003E7__wrap3 != null)
			{
				_003C_003E7__wrap3.Dispose();
			}
		}

		private bool MoveNext()
		{
			bool result;
			try
			{
				int num = _003C_003E1__state;
				AFNAEDFAIAI aFNAEDFAIAI = _003C_003E4__this;
				if (num == 0)
				{
					_003C_003E1__state = -1;
					List<KOALNCOOKKG> list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.INPKPAIDFMK(roomId);
					LoggerHelper.Info($"StartCoroutine furnitureEntities.Count = {list.Count}");
					_003C_003E7__wrap1 = list.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_01c2;
				}
				if (num == 1)
				{
					_003C_003E1__state = -4;
					goto IL_019e;
				}
				result = false;
				goto end_IL_0000;
				IL_019e:
				if (!_003C_003E7__wrap3.MoveNext())
				{
					LPPHLEGPGFA();
					_003C_003E7__wrap3 = null;
					_003CfurnitureEntity_003E5__3 = null;
					goto IL_01c2;
				}
				uint current = _003C_003E7__wrap3.Current;
				HDBDOJNLIMC dataById = LKPKEOCIFAI.OFGCGHJPACJ.GetDataById(current);
				if (dataById.AFIBIPACKNA == 1 || dataById.AFIBIPACKNA == 2)
				{
					aFNAEDFAIAI.FKCMCNJMOMK(roomId, _003CfurnitureEntity_003E5__3, current);
				}
				else if (dataById.AFIBIPACKNA == 3)
				{
					aFNAEDFAIAI.IJFPNFPLPBF(roomId, _003CfurnitureEntity_003E5__3, current);
				}
				_003C_003E2__current = new WaitForSeconds(0.05f);
				_003C_003E1__state = 1;
				result = true;
				goto end_IL_0000;
				IL_01c2:
				while (true)
				{
					if (_003C_003E7__wrap1.MoveNext())
					{
						_003CfurnitureEntity_003E5__3 = _003C_003E7__wrap1.Current;
						if (!aFNAEDFAIAI.APBOMCDEKGM.ContainsKey(roomId))
						{
							result = false;
							CFLOAMBEKHM();
							break;
						}
						if (_003CfurnitureEntity_003E5__3 == null || _003CfurnitureEntity_003E5__3.OEGPPIBHOMI.LIHMGAABBDM == 0)
						{
							continue;
						}
						ICINGNDDFEK dataById2 = LKPKEOCIFAI.NCAHBHGBAKJ.GetDataById(_003CfurnitureEntity_003E5__3.OEGPPIBHOMI.LIHMGAABBDM);
						if (dataById2 == null || dataById2.NDOJOCLFNJM.Count <= 0)
						{
							continue;
						}
						_003C_003E7__wrap3 = dataById2.NDOJOCLFNJM.GetEnumerator();
						_003C_003E1__state = -4;
						goto IL_019e;
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap1 = default;
					if (aFNAEDFAIAI.APBOMCDEKGM.ContainsKey(roomId))
					{
						aFNAEDFAIAI.APBOMCDEKGM.Remove(roomId);
					}
					result = false;
					break;
				}
				end_IL_0000:;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
			return result;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class OPMAIBKBGIN
	{
		public uint furnitureId;

		internal int OOJEHLLJABA(AGHCPJJAOJM x, AGHCPJJAOJM y)
		{
			bool flag = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.LHFLAOONEJC(x.ELICMKOKKFL, furnitureId);
			bool flag2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.PCOOCOGAEDK(x.ELICMKOKKFL, furnitureId);
			bool flag3 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.LHFLAOONEJC(y.ELICMKOKKFL, furnitureId);
			bool flag4 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.PCOOCOGAEDK(y.ELICMKOKKFL, furnitureId);
			if (flag != flag3)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			if (flag2 != flag4)
			{
				if (!flag2)
				{
					return 1;
				}
				return -1;
			}
			if (x.NMNEGHKEJHB >= y.NMNEGHKEJHB)
			{
				return 1;
			}
			return -1;
		}

		public OPMAIBKBGIN()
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

	public GameObject JCLMCLNMAKE;

	public GameObject BPKHPPEIBDM;

	public GameObject LDHEOPJKOBH;

	public GameObject JKGGCECGBIG;

	public GameObject GAKOGNJOLLG;

	public GameObject DFHOKNMLNEA;

	public GameObject NJJPFLNOOFC;

	public GameObject GAJPDDMKBBH;

	public Transform ACOJLKFKNIB;

	private Dictionary<uint, List<JPHIEDAEGFF>> DNFLDBFNHMI = new Dictionary<uint, List<JPHIEDAEGFF>>();

	private Dictionary<uint, List<FDDINJKFHHA>> AGILLPNPFDK = new Dictionary<uint, List<FDDINJKFHHA>>();

	private Dictionary<uint, GameObject> POGABBFPLML = new Dictionary<uint, GameObject>();

	private Dictionary<uint, List<GameObject>> LFDFFGCHFFN = new Dictionary<uint, List<GameObject>>();

	private Dictionary<uint, List<GameObject>> MJILBPMHLMM = new Dictionary<uint, List<GameObject>>();

	private Dictionary<uint, IEnumerator> APBOMCDEKGM = new Dictionary<uint, IEnumerator>();

	public LJDJPNNFFDG HOPBGAMCIFN;

	public static bool MMOKBKIKKDE = true;

	public static List<float> PHJBGAHBAPM = new List<float> { 5f };

	public static float AJNMNFHPCLH = -1f;

	public static bool HFDEFGENIFG = false;

	private KODADNOCELN PMFFIKHJPNN;

	public bool HEKDAKMJOPG;

	private bool KDLMDOKJEBF;

	private Dictionary<uint, List<ELGFJLBOJMN>> BIBLBAFNILJ = new Dictionary<uint, List<ELGFJLBOJMN>>();

	public GameObject INBIMCAGHBC;

	public GameObject FLLCAMFFDPP;

	private Dictionary<uint, List<GameObject>> PIJEMJBMLBE = new Dictionary<uint, List<GameObject>>();

	private Dictionary<uint, GameObject> MLJINPONJKF = new Dictionary<uint, GameObject>();

	public void LDKOOJIPNPH(uint FGGOFDJBDKM, FDDINJKFHHA FPGEFLMBLHH)
	{
		if (FPGEFLMBLHH != null && AGILLPNPFDK.TryGetValue(FGGOFDJBDKM, out var value))
		{
			FPGEFLMBLHH.GCOIBHGFMOC();
			if (value.Contains(FPGEFLMBLHH))
			{
				value.Remove(FPGEFLMBLHH);
			}
		}
	}

	private void ELPILDIJPIC(uint FGGOFDJBDKM)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FPCONPIFEKA() == null)
		{
			return;
		}
		foreach (KOALNCOOKKG item in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FCNNFCGKCED(FGGOFDJBDKM))
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.EENLEOJHMGF(item.GBNCDMBLKMC());
		}
	}

	public AGHCPJJAOJM PHLKPDDFKFH(uint FGGOFDJBDKM, uint FCPGFIFHLFO)
	{
		OPMAIBKBGIN CS_0024_003C_003E8__locals7 = new OPMAIBKBGIN();
		CS_0024_003C_003E8__locals7.furnitureId = FCPGFIFHLFO;
		if (!LobbyHelper.AJNNEDLFFAO(FGGOFDJBDKM))
		{
			return null;
		}
		LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(CS_0024_003C_003E8__locals7.furnitureId);
		if (dataById == null || dataById.IPOOPDILLBG == 0)
		{
			return null;
		}
		bool flag = Singleton<KCCEOAPFOEH>.Instance.FAKIDMEIPPK(CS_0024_003C_003E8__locals7.furnitureId);
		if ((dataById.JIIPDDKNOML == 1 || dataById.JIIPDDKNOML == 2) && dataById.PKIOIDKPECP != MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curSelFlowerRoomId)
		{
			return null;
		}
		List<KIFAHDCJPML> list = HJFIHDFHLNM.IBFBHCPJHPP(dataById.PMCABJDFNDH);
		List<AGHCPJJAOJM> list2 = new List<AGHCPJJAOJM>();
		foreach (KIFAHDCJPML item in list)
		{
			RepeatedField<uint> repeatedField = BNBIEELLEML.BAPPFLKMIFO(item);
			for (int i = 0; i < repeatedField.Count; i++)
			{
				uint num = repeatedField[i];
				AGHCPJJAOJM dataById2 = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(num);
				if (dataById2 != null && (dataById2.LNPJBCONEJK || flag) && KODADNOCELN.DDJOICBAOMO(dataById2.ELICMKOKKFL, item) && dataById2.CDAKKNPHNLP)
				{
					list2.Add(dataById2);
				}
			}
		}
		if (list2.Count > 0)
		{
			list2.Sort((AGHCPJJAOJM x, AGHCPJJAOJM y) =>
			{
				bool flag2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.LHFLAOONEJC(x.ELICMKOKKFL, CS_0024_003C_003E8__locals7.furnitureId);
				bool flag3 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.PCOOCOGAEDK(x.ELICMKOKKFL, CS_0024_003C_003E8__locals7.furnitureId);
				bool flag4 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.LHFLAOONEJC(y.ELICMKOKKFL, CS_0024_003C_003E8__locals7.furnitureId);
				bool flag5 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.PCOOCOGAEDK(y.ELICMKOKKFL, CS_0024_003C_003E8__locals7.furnitureId);
				if (flag2 != flag4)
				{
					if (!flag2)
					{
						return 1;
					}
					return -1;
				}
				if (flag3 != flag5)
				{
					if (!flag3)
					{
						return 1;
					}
					return -1;
				}
				return (x.NMNEGHKEJHB >= y.NMNEGHKEJHB) ? 1 : (-1);
			});
			return list2.get_Item(0);
		}
		return null;
	}

	public void DMEFFBKPJNO(bool KGLHBNLBMMA)
	{
		JCLMCLNMAKE.KJKHOEOBEPE(KGLHBNLBMMA);
		BPKHPPEIBDM.KJKHOEOBEPE(KGLHBNLBMMA);
		INBIMCAGHBC.KJKHOEOBEPE(KGLHBNLBMMA);
		FLLCAMFFDPP.KJKHOEOBEPE(KGLHBNLBMMA);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.BGDBIELGLEN(KGLHBNLBMMA);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.CDAJKAKDJLP.KJKHOEOBEPE(KGLHBNLBMMA);
	}

	private void JPNOPOCODEK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.RoomDynamicFurnitureLoaded, EEFECIIHEOG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.SwitchInteractBtn, JOLMNGADNMA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnCommanderLoaded, ONBPEJIFFKH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5010u, JNNEEHDGNIL);
	}

	public void JHOIPFDPFKF(uint FGGOFDJBDKM, uint MAPBNAFHLBB)
	{
		FDDINJKFHHA fPGEFLMBLHH = FGEMCFANFAG(MAPBNAFHLBB);
		LDKOOJIPNPH(FGGOFDJBDKM, fPGEFLMBLHH);
	}

	public void IPKJDBHELHF(uint FGGOFDJBDKM)
	{
		CABKEENHMCD dataById = LKPKEOCIFAI.ODJLNDLFOCC.GetDataById(FGGOFDJBDKM, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		if (!BIBLBAFNILJ.ContainsKey(FGGOFDJBDKM))
		{
			BIBLBAFNILJ.Add(FGGOFDJBDKM, new List<ELGFJLBOJMN>());
		}
		if (!BIBLBAFNILJ.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return;
		}
		List<uint> list = value.Select((ELGFJLBOJMN e) => e.LLAFIOMCEOA.LKAOHFHADIF).ToList();
		foreach (uint item in dataById.OOHGMMINDGJ)
		{
			if (list.Contains(item))
			{
				continue;
			}
			EKFEIILACBC dataById2 = LKPKEOCIFAI.DPGMMJLMJDK.GetDataById(item);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.Normal)
			{
				AOCNCHBALPK aOCNCHBALPK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.GOIMCNGCGPJ;
				if (aOCNCHBALPK == null || aOCNCHBALPK.LFCEIDHJLBJ == null || aOCNCHBALPK.LFCEIDHJLBJ.JNBLNFNJDMC.IndexOf(dataById2.JDPLBAMGNAN) < 0)
				{
					continue;
				}
			}
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num >= dataById2.ACFFDNHHDGH && num <= dataById2.GINCOJIAGKC)
			{
				ELGFJLBOJMN eLGFJLBOJMN = new ELGFJLBOJMN();
				eLGFJLBOJMN.LPGHBBNLIFA(item);
				value.Add(eLGFJLBOJMN);
			}
		}
	}

	public FDDINJKFHHA GGMEGBFNIAK(uint FGGOFDJBDKM, uint MAPBNAFHLBB)
	{
		if (AGILLPNPFDK.TryGetValue(FGGOFDJBDKM, out var value))
		{
			foreach (FDDINJKFHHA item in value)
			{
				if (item.MAPBNAFHLBB == MAPBNAFHLBB)
				{
					return item;
				}
			}
		}
		return null;
	}

	private void CKKPHPHGJLO(GameObject MMFGENKBAJP, GPDCPOHFKPD GAHAKGEJNBO, OOEDOMCFFAM OKOHJMONMDH)
	{
		if (MMFGENKBAJP == null || GAHAKGEJNBO == null)
		{
			return;
		}
		PlayableDirector component = MMFGENKBAJP.GetComponent<PlayableDirector>();
		if (component == null)
		{
			return;
		}
		FEBFGMODJPK.BGELHLAHDAK(component, OKOHJMONMDH.HACANAMJBIG, CFBHFDKHMPL.AimoTimeline);
		foreach (PlayableBinding output in component.playableAsset.outputs)
		{
			if (output.streamName.Contains("Character"))
			{
				component.SetGenericBinding(output.sourceObject, GAHAKGEJNBO.LLJMDMEOLKJ);
				break;
			}
		}
		MMFGENKBAJP.transform.Find("Camera").KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void GJMBHPLBABC(uint FGGOFDJBDKM)
	{
		DOHDBGABEPF CS_0024_003C_003E8__locals5 = new DOHDBGABEPF();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.roomId = FGGOFDJBDKM;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.LANPFADCPIO(CS_0024_003C_003E8__locals5.roomId, (bool refresh) =>
		{
			if (refresh)
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.FDFGGHPEJGN(CS_0024_003C_003E8__locals5.roomId);
			}
		});
	}

	public FFOKLPLMDBJ IPBDOAJPGCC(uint MAPBNAFHLBB, uint FODFCDFMHCG)
	{
		JPHIEDAEGFF jPHIEDAEGFF = JBFBJMNODFO(MAPBNAFHLBB);
		if (jPHIEDAEGFF == null)
		{
			return null;
		}
		FFOKLPLMDBJ fFOKLPLMDBJ = new FFOKLPLMDBJ();
		fFOKLPLMDBJ.OEEJMMKLOLE = FODFCDFMHCG;
		fFOKLPLMDBJ.HFECNFHCGGM = jPHIEDAEGFF.OJCCFPONFAC.GCOIMLPPGIH;
		fFOKLPLMDBJ.NDOJOCLFNJM = jPHIEDAEGFF.MAPBNAFHLBB;
		fFOKLPLMDBJ.DCLAJKEOCMC = jPHIEDAEGFF.AOCJKIDLGLN();
		fFOKLPLMDBJ.FPLPCCIOLMC();
		fFOKLPLMDBJ.FOIOJMIOPJE();
		return fFOKLPLMDBJ;
	}

	public JPHIEDAEGFF JNIBJBMMBMJ(uint FGGOFDJBDKM, uint MAPBNAFHLBB)
	{
		if (DNFLDBFNHMI.TryGetValue(FGGOFDJBDKM, out var value))
		{
			foreach (JPHIEDAEGFF item in value)
			{
				if (item.MAPBNAFHLBB == MAPBNAFHLBB)
				{
					return item;
				}
			}
		}
		return null;
	}

	public void AHNIHLCOEEE(uint FGGOFDJBDKM, GameObject HLIJHMHMDEA, GameObject CBNMHOOMGPI)
	{
		if (LFDFFGCHFFN.TryGetValue(FGGOFDJBDKM, out var value) && HLIJHMHMDEA != null)
		{
			value.Remove(HLIJHMHMDEA);
		}
		if (MJILBPMHLMM.TryGetValue(FGGOFDJBDKM, out var value2) && CBNMHOOMGPI != null)
		{
			value2.Remove(CBNMHOOMGPI);
		}
	}

	public void GHBFMPGJLBH(uint FGGOFDJBDKM, FDDINJKFHHA BPNAMLNEDMJ)
	{
		if (AGILLPNPFDK.TryGetValue(FGGOFDJBDKM, out var value))
		{
			value.Add(BPNAMLNEDMJ);
			return;
		}
		AGILLPNPFDK.Add(FGGOFDJBDKM, new List<FDDINJKFHHA> { BPNAMLNEDMJ });
	}

	private GameObject CAMANLKCIBJ(uint FGGOFDJBDKM, string HDMDHPJBBHP)
	{
		PIJEMJBMLBE.TryGetValue(FGGOFDJBDKM, out var value);
		if (value == null)
		{
			return null;
		}
		foreach (GameObject item in value)
		{
			if (null != item && item.name == HDMDHPJBBHP)
			{
				return item;
			}
		}
		return null;
	}

	private void MLFDDCJFJMM(uint FGGOFDJBDKM, bool MJGPOGGHDLM)
	{
		if (POGABBFPLML.TryGetValue(FGGOFDJBDKM, out var value))
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(value);
			POGABBFPLML.Remove(FGGOFDJBDKM);
		}
		if (LFDFFGCHFFN.ContainsKey(FGGOFDJBDKM))
		{
			LFDFFGCHFFN.Remove(FGGOFDJBDKM);
		}
		if (MJILBPMHLMM.ContainsKey(FGGOFDJBDKM))
		{
			MJILBPMHLMM.Remove(FGGOFDJBDKM);
		}
		NCMBHFCJEFF(FGGOFDJBDKM);
		GAAMHCAECAA(FGGOFDJBDKM);
		DAAPEMAOKBP(FGGOFDJBDKM);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.MKBPIPMIMCK(FGGOFDJBDKM);
		CLIHGCOJNJK(FGGOFDJBDKM);
		if (APBOMCDEKGM.TryGetValue(FGGOFDJBDKM, out var value2))
		{
			GameRoot.Instance.StopCoroutine(value2);
			APBOMCDEKGM.Remove(FGGOFDJBDKM);
		}
	}

	private void HDDDMCNHCHL()
	{
		bool activeInHierarchy = INBIMCAGHBC.activeInHierarchy;
		if (activeInHierarchy != KDLMDOKJEBF)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.LNCBMKGEDDA(activeInHierarchy);
			KDLMDOKJEBF = activeInHierarchy;
		}
	}

	public ulong EPNIPEANFIM(uint MAPBNAFHLBB)
	{
		return Singleton<ELCLECKEIGP>.Instance.OIOKMBJKLKD(MAPBNAFHLBB)?.HOHEFNPLCLH ?? 0;
	}

	private void GBMLOPPDCKN(uint FGGOFDJBDKM, bool NMKBPEICFOB)
	{
		if (NMKBPEICFOB)
		{
			FDFGGHPEJGN(FGGOFDJBDKM);
			OBMFLGDBFJA(FGGOFDJBDKM);
			PBMFKBCAFMG(FGGOFDJBDKM);
			IPKJDBHELHF(FGGOFDJBDKM);
			ELPILDIJPIC(FGGOFDJBDKM);
		}
	}

	public (string, bool) MBKKGGABLJG(uint FGGOFDJBDKM, bool DJGHFONBCHN = false)
	{
		string item = "";
		bool flag = LobbyHelper.ELPMFBDPLID() | DJGHFONBCHN;
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
		if (dataById.JHDMDHAHHCG == 0)
		{
			return (item, flag);
		}
		BDFCAFEJNNF dataById2 = LKPKEOCIFAI.EIFIJOAHBNO.GetDataById(dataById.JHDMDHAHHCG);
		Dictionary<uint, uint> oFPNBJBKEOG = Singleton<ELCLECKEIGP>.Instance.OFPNBJBKEOG;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.Normal)
		{
			LBFLJAKKFNM dataById3 = LKPKEOCIFAI.PIFGBGAFOPC.GetDataById(ANFAJBAKEBN(), ignoreEmpty: true);
			if (dataById3 != null)
			{
				if (dataById3.NKLOIHCAJOG.Count > 0)
				{
					foreach (uint item2 in dataById3.NKLOIHCAJOG)
					{
						CICEIHNEBKK dataById4 = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(item2);
						if (dataById4 == null)
						{
							continue;
						}
						foreach (uint item3 in dataById4.NLALHJPFMHC)
						{
							IHDMGCPOKLN dataById5 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(item3);
							if (dataById5 != null && dataById5.MEENMNCCEFJ == dataById.JHDMDHAHHCG)
							{
								flag = flag || string.IsNullOrEmpty(dataById5.GBJCOJJGHGE);
								item = (flag ? dataById5.IAKMBLNNDOG : dataById5.GBJCOJJGHGE);
							}
						}
					}
				}
				else if (dataById3.ANIKJFPGFHO.Count > 0)
				{
					foreach (uint item4 in dataById3.ANIKJFPGFHO)
					{
						CONDFODNIPL dataById6 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item4);
						if (dataById6 != null && dataById6.EBGDFPKGDBA != 0)
						{
							IHDMGCPOKLN dataById7 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(dataById6.EBGDFPKGDBA);
							if (dataById7 != null && dataById7.MEENMNCCEFJ == dataById.JHDMDHAHHCG)
							{
								flag = flag || string.IsNullOrEmpty(dataById7.GBJCOJJGHGE);
								item = (flag ? dataById7.IAKMBLNNDOG : dataById7.GBJCOJJGHGE);
								break;
							}
						}
					}
				}
			}
		}
		else if (oFPNBJBKEOG != null && oFPNBJBKEOG.ContainsKey(dataById2.ONFNKGIOIAH[0]))
		{
			CONDFODNIPL dataById8 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(oFPNBJBKEOG.get_Item(dataById2.ONFNKGIOIAH[0]));
			if (dataById8 != null)
			{
				IHDMGCPOKLN dataById9 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(dataById8.EBGDFPKGDBA);
				if (dataById9 != null)
				{
					flag = flag || string.IsNullOrEmpty(dataById9.GBJCOJJGHGE);
					item = (flag ? dataById9.IAKMBLNNDOG : dataById9.GBJCOJJGHGE);
				}
			}
		}
		else
		{
			FOGKDJMNAMG fOGKDJMNAMG = Singleton<ELCLECKEIGP>.Instance.AOIFEFKKPFO(FGGOFDJBDKM);
			if (fOGKDJMNAMG != null && fOGKDJMNAMG.GPENOCLDAFF.ContainsKey(dataById2.ONFNKGIOIAH[0]) && fOGKDJMNAMG.GPENOCLDAFF[dataById2.ONFNKGIOIAH[0]] != 0)
			{
				CONDFODNIPL dataById10 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(fOGKDJMNAMG.GPENOCLDAFF[dataById2.ONFNKGIOIAH[0]]);
				if (dataById10 != null)
				{
					IHDMGCPOKLN dataById11 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(dataById10.EBGDFPKGDBA);
					if (dataById11 != null)
					{
						flag = flag || string.IsNullOrEmpty(dataById11.GBJCOJJGHGE);
						item = (flag ? dataById11.IAKMBLNNDOG : dataById11.GBJCOJJGHGE);
					}
				}
			}
		}
		return (item, flag);
	}

	public void OADCPPEGPMP(uint FGGOFDJBDKM, uint MAPBNAFHLBB)
	{
		JPHIEDAEGFF fPGEFLMBLHH = JBFBJMNODFO(MAPBNAFHLBB);
		MOCBAFNAEGF(FGGOFDJBDKM, fPGEFLMBLHH);
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GBMLOPPDCKN += GBMLOPPDCKN;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MLFDDCJFJMM += MLFDDCJFJMM;
		FGJBANIBOHB();
		JKGGCECGBIG = new GameObject("[LobbyCollider]");
		JCLMCLNMAKE = new GameObject("[LobbyModelRoot]");
		JCLMCLNMAKE.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform);
		OCPKOJOMJJE.IBHLNCGFODE(JCLMCLNMAKE, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
		BPKHPPEIBDM = new GameObject("[LobbyModelNpcRoot]");
		BPKHPPEIBDM.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform);
		OCPKOJOMJJE.IBHLNCGFODE(BPKHPPEIBDM, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
		LDHEOPJKOBH = new GameObject("[LobbyOrnamentRoot]");
		LDHEOPJKOBH.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform);
		OCPKOJOMJJE.IBHLNCGFODE(LDHEOPJKOBH, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
		GAKOGNJOLLG = new GameObject("[LobbyInteractRoot]");
		GAKOGNJOLLG.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform);
		OCPKOJOMJJE.IBHLNCGFODE(GAKOGNJOLLG, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
		INBIMCAGHBC = new GameObject("[LobbyModelTimelineRoot]");
		INBIMCAGHBC.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform);
		FLLCAMFFDPP = new GameObject("[LobbyModelNPCTimelineRoot]");
		FLLCAMFFDPP.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform);
		DFHOKNMLNEA = new GameObject("[Lobby3DUIRoot]");
		DFHOKNMLNEA.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform);
		NJJPFLNOOFC = new GameObject("[LobbyInteractUIRoot]");
		NJJPFLNOOFC.transform.SetParent(DFHOKNMLNEA.transform);
		GAJPDDMKBBH = new GameObject("[LobbySkinViewRoot]");
		GAJPDDMKBBH.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform);
		OCPKOJOMJJE.IBHLNCGFODE(GAJPDDMKBBH, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
		GameObject gameObject = new GameObject("[TmpLoadLobbyModelRoot]");
		gameObject.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		gameObject.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform);
		ACOJLKFKNIB = gameObject.transform;
		HOPBGAMCIFN = new LJDJPNNFFDG();
		PHJBGAHBAPM.Clear();
		foreach (double item in LKPKEOCIFAI.IHMIGPPBMCB.AAHJPPEKDDP)
		{
			PHJBGAHBAPM.Add((float)item);
		}
		if (AJNMNFHPCLH < 0f)
		{
			AJNMNFHPCLH = (float)LKPKEOCIFAI.IHMIGPPBMCB.DFDLEOOOKEL;
		}
		Singleton<FHBNACNALEO>.Instance.MPCNKJNKGOL();
		IIMBPBCLGMM();
		PNGALGJBKLF();
	}

	public JPHIEDAEGFF GHNNMNBIHLN(uint FGGOFDJBDKM, uint MAPBNAFHLBB, EHHOIKPPCHM OJCCFPONFAC, Vector3 OPADFCOKLIM, float CLALBDDEFAK = 0f)
	{
		JPHIEDAEGFF jPHIEDAEGFF = JNIBJBMMBMJ(FGGOFDJBDKM, MAPBNAFHLBB);
		if (jPHIEDAEGFF != null)
		{
			jPHIEDAEGFF.PCMOOLMCOCH(OJCCFPONFAC, CLALBDDEFAK);
			return jPHIEDAEGFF;
		}
		JPHIEDAEGFF jPHIEDAEGFF2 = new JPHIEDAEGFF(JFCJDAOEKNB.Handmade, MAPBNAFHLBB, OJCCFPONFAC, OPADFCOKLIM, CLALBDDEFAK);
		jPHIEDAEGFF2.GHHMGPGKEBD();
		NIAOHDEJAGB(FGGOFDJBDKM, jPHIEDAEGFF2);
		return jPHIEDAEGFF2;
	}

	public void NCMBHFCJEFF(uint FGGOFDJBDKM)
	{
		if (!DNFLDBFNHMI.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return;
		}
		foreach (JPHIEDAEGFF item in value)
		{
			item.GCOIBHGFMOC();
		}
		value.Clear();
		DNFLDBFNHMI.Remove(FGGOFDJBDKM);
	}

	public List<JNJGMKLLICE> KBLAJDFGNLJ(uint FGGOFDJBDKM)
	{
		List<JNJGMKLLICE> list = new List<JNJGMKLLICE>();
		if (DNFLDBFNHMI.ContainsKey(FGGOFDJBDKM))
		{
			foreach (JPHIEDAEGFF item in DNFLDBFNHMI.get_Item(FGGOFDJBDKM))
			{
				if (item.OJCCFPONFAC.OEEJMMKLOLE == 0)
				{
					JNJGMKLLICE jNJGMKLLICE = new JNJGMKLLICE();
					jNJGMKLLICE.HFECNFHCGGM = item.OJCCFPONFAC.GCOIMLPPGIH;
					jNJGMKLLICE.NDOJOCLFNJM = item.MAPBNAFHLBB;
					jNJGMKLLICE.DCLAJKEOCMC = item.AOCJKIDLGLN();
					jNJGMKLLICE.FPLPCCIOLMC();
					jNJGMKLLICE.FOIOJMIOPJE();
					list.Add(jNJGMKLLICE);
				}
			}
		}
		return list;
	}

	private void CLIHGCOJNJK(uint FGGOFDJBDKM)
	{
		PIJEMJBMLBE.TryGetValue(FGGOFDJBDKM, out var value);
		if (value == null)
		{
			return;
		}
		foreach (GameObject item in value)
		{
			if (!(item == null))
			{
				PlayableDirector component = item.GetComponent<PlayableDirector>();
				if (component != null)
				{
					component.Stop();
				}
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
			}
		}
	}

	public void GAAMHCAECAA(uint FGGOFDJBDKM)
	{
		if (!AGILLPNPFDK.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return;
		}
		foreach (FDDINJKFHHA item in value)
		{
			item.GCOIBHGFMOC();
		}
		value.Clear();
		AGILLPNPFDK.Remove(FGGOFDJBDKM);
	}

	public void CKILGIFCOAF(uint FGGOFDJBDKM)
	{
		foreach (KOALNCOOKKG item in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.INPKPAIDFMK(FGGOFDJBDKM))
		{
			if (item == null || item.OEGPPIBHOMI.LIHMGAABBDM == 0)
			{
				continue;
			}
			ICINGNDDFEK dataById = LKPKEOCIFAI.NCAHBHGBAKJ.GetDataById(item.OEGPPIBHOMI.LIHMGAABBDM);
			if (dataById == null || dataById.NDOJOCLFNJM.Count <= 0)
			{
				continue;
			}
			foreach (uint item2 in dataById.NDOJOCLFNJM)
			{
				HDBDOJNLIMC dataById2 = LKPKEOCIFAI.OFGCGHJPACJ.GetDataById(item2);
				if (dataById2.AFIBIPACKNA == 1 || dataById2.AFIBIPACKNA == 2)
				{
					FKCMCNJMOMK(FGGOFDJBDKM, item, item2);
				}
				else if (dataById2.AFIBIPACKNA == 3)
				{
					IJFPNFPLPBF(FGGOFDJBDKM, item, item2);
				}
			}
		}
	}

	private void OBMFLGDBFJA(uint FGGOFDJBDKM)
	{
		if (POGABBFPLML.ContainsKey(FGGOFDJBDKM))
		{
			return;
		}
		string text = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.KBGHEAJLIEK(FGGOFDJBDKM);
		if (!MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(text);
			if (gameObject != null)
			{
				gameObject.transform.SetParent(JKGGCECGBIG.transform);
				gameObject.transform.MDCAEBBOIKK();
				POGABBFPLML.Add(FGGOFDJBDKM, gameObject);
			}
		}
	}

	public void NNMHAHDJIGK(uint FGGOFDJBDKM, uint FCPGFIFHLFO)
	{
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
		if (dataById == null)
		{
			return;
		}
		AGAHMDALJKE dataById2 = LKPKEOCIFAI.AGKFOALJKCC.GetDataById(dataById.PKIOIDKPECP);
		if (dataById2 == null || dataById2.HGDCIDANMCL.Count <= 0)
		{
			return;
		}
		KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(FCPGFIFHLFO);
		if (kOALNCOOKKG == null || kOALNCOOKKG.OEGPPIBHOMI.LIHMGAABBDM == 0)
		{
			return;
		}
		ICINGNDDFEK dataById3 = LKPKEOCIFAI.NCAHBHGBAKJ.GetDataById(kOALNCOOKKG.OEGPPIBHOMI.LIHMGAABBDM);
		if (dataById3 == null || dataById3.NDOJOCLFNJM.Count <= 0)
		{
			return;
		}
		foreach (uint item in dataById3.NDOJOCLFNJM)
		{
			HDBDOJNLIMC dataById4 = LKPKEOCIFAI.OFGCGHJPACJ.GetDataById(item);
			if (dataById4.AFIBIPACKNA == 1 || dataById4.AFIBIPACKNA == 2)
			{
				FKCMCNJMOMK(FGGOFDJBDKM, kOALNCOOKKG, item);
			}
			else if (dataById4.AFIBIPACKNA == 3)
			{
				IJFPNFPLPBF(FGGOFDJBDKM, kOALNCOOKKG, item);
			}
		}
	}

	public GameObject KGBAPEODOEK(uint FGGOFDJBDKM)
	{
		if (!POGABBFPLML.ContainsKey(FGGOFDJBDKM))
		{
			OBMFLGDBFJA(FGGOFDJBDKM);
		}
		if (!POGABBFPLML.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return null;
		}
		return value;
	}

	public void IFMEGGNPICA(uint FGGOFDJBDKM, uint FCPGFIFHLFO = 0u)
	{
		Dictionary<uint, uint> oFPNBJBKEOG = Singleton<ELCLECKEIGP>.Instance.OFPNBJBKEOG;
		FOGKDJMNAMG fOGKDJMNAMG = Singleton<ELCLECKEIGP>.Instance.AOIFEFKKPFO(FGGOFDJBDKM);
		if (fOGKDJMNAMG == null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Normal && oFPNBJBKEOG.Count == 0)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.OMNMHBJHDPF(FGGOFDJBDKM);
			return;
		}
		if (FCPGFIFHLFO != 0)
		{
			KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(FCPGFIFHLFO);
			if (kOALNCOOKKG != null)
			{
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.Normal)
				{
					DOBDOECLNEJ(FGGOFDJBDKM, kOALNCOOKKG);
				}
				else if (oFPNBJBKEOG.ContainsKey(FCPGFIFHLFO))
				{
					kOALNCOOKKG.HGHLFDPBKGO(oFPNBJBKEOG.get_Item(FCPGFIFHLFO));
				}
				else if (fOGKDJMNAMG != null && fOGKDJMNAMG.GPENOCLDAFF.ContainsKey(FCPGFIFHLFO))
				{
					kOALNCOOKKG.HGHLFDPBKGO(fOGKDJMNAMG.GPENOCLDAFF[FCPGFIFHLFO]);
				}
				else
				{
					kOALNCOOKKG.BNNFCDLNJCN();
				}
			}
			return;
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.Normal)
		{
			DOBDOECLNEJ(FGGOFDJBDKM);
			return;
		}
		foreach (KOALNCOOKKG item in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FCNNFCGKCED(FGGOFDJBDKM))
		{
			if (item.MLLIOADHKLB)
			{
				item.HGHLFDPBKGO(item.DHKDAEOFAHE.ANMNDKFBGLL);
			}
			else if (oFPNBJBKEOG.ContainsKey(item.FCPGFIFHLFO))
			{
				item.HGHLFDPBKGO(oFPNBJBKEOG.get_Item(item.FCPGFIFHLFO));
			}
			else if (fOGKDJMNAMG != null && fOGKDJMNAMG.GPENOCLDAFF.ContainsKey(item.FCPGFIFHLFO))
			{
				item.HGHLFDPBKGO(fOGKDJMNAMG.GPENOCLDAFF[item.FCPGFIFHLFO]);
			}
			else
			{
				item.BNNFCDLNJCN();
			}
		}
	}

	public void DAAPEMAOKBP(uint FGGOFDJBDKM)
	{
		if (!BIBLBAFNILJ.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return;
		}
		foreach (ELGFJLBOJMN item in value)
		{
			item.GCOIBHGFMOC();
		}
		BIBLBAFNILJ.Remove(FGGOFDJBDKM);
	}

	public FDDINJKFHHA LNCNHLGJKMC(uint FGGOFDJBDKM, uint MAPBNAFHLBB, LJPHMKHDDBJ MEOHIBDHJDK, Transform AIMCDNPIIOC, Vector3 OPADFCOKLIM, bool FNKJOCINKBI, float CLALBDDEFAK = 0f)
	{
		FDDINJKFHHA fDDINJKFHHA = GGMEGBFNIAK(FGGOFDJBDKM, MAPBNAFHLBB);
		if (fDDINJKFHHA != null)
		{
			if (fDDINJKFHHA.MEOHIBDHJDK.HOHEFNPLCLH != MEOHIBDHJDK.HOHEFNPLCLH)
			{
				fDDINJKFHHA.PCMOOLMCOCH(MEOHIBDHJDK);
			}
			return fDDINJKFHHA;
		}
		FDDINJKFHHA fDDINJKFHHA2 = new FDDINJKFHHA(JFCJDAOEKNB.Weapon, MAPBNAFHLBB, MEOHIBDHJDK, AIMCDNPIIOC, OPADFCOKLIM, FNKJOCINKBI, CLALBDDEFAK);
		fDDINJKFHHA2.GHHMGPGKEBD();
		GHBFMPGJLBH(FGGOFDJBDKM, fDDINJKFHHA2);
		return fDDINJKFHHA2;
	}

	public bool CFGOBPJGBEI(uint FGGOFDJBDKM)
	{
		if (!LobbyHelper.DKMMAMJLFPG(FGGOFDJBDKM))
		{
			return false;
		}
		AGAHMDALJKE dataById = LKPKEOCIFAI.AGKFOALJKCC.GetDataById(FGGOFDJBDKM);
		if (dataById != null)
		{
			foreach (uint item in dataById.HGDCIDANMCL)
			{
				AGHCPJJAOJM aGHCPJJAOJM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.PHLKPDDFKFH(FGGOFDJBDKM, item);
				if (aGHCPJJAOJM != null && LEFFGHLJIFD(aGHCPJJAOJM.ELICMKOKKFL, item, FGGOFDJBDKM) > 0)
				{
					return true;
				}
			}
		}
		foreach (uint item2 in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunNpcManager.MAFINMMFNBI())
		{
			FKMNILKEKEL dataById2 = LKPKEOCIFAI.EDNMADKKMCG.GetDataById(item2);
			if (dataById2 == null)
			{
				continue;
			}
			foreach (uint item3 in dataById2.NCAGOAPHEGC)
			{
				INDMBFPAEKH dataById3 = LKPKEOCIFAI.LFOLBPCKLGE.GetDataById(item3);
				if (dataById3 == null || dataById3.DFIEAENAOEP != FGGOFDJBDKM || dataById2.FIPEMHKGJEO.Count <= 0)
				{
					continue;
				}
				foreach (uint item4 in dataById2.FIPEMHKGJEO)
				{
					uint fCPGFIFHLFO = item2 * LDOHMAOADFM.ONPCFJLBFBD;
					if (LHFLAOONEJC(item4, fCPGFIFHLFO))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public void EBNPLFEPBMM(uint FCPGFIFHLFO, uint MAPBNAFHLBB)
	{
		KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(FCPGFIFHLFO);
		if (kOALNCOOKKG != null)
		{
			FKCMCNJMOMK(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH, kOALNCOOKKG, MAPBNAFHLBB);
		}
	}

	public void IJFPNFPLPBF(uint FGGOFDJBDKM, KOALNCOOKKG ELMFNGIGAFA, uint MAPBNAFHLBB)
	{
		KGKELGJCHDC kGKELGJCHDC = Singleton<ELCLECKEIGP>.Instance.OIOKMBJKLKD(MAPBNAFHLBB);
		if (kGKELGJCHDC == null)
		{
			MKINMMJENFP(FGGOFDJBDKM, MAPBNAFHLBB);
			return;
		}
		LoggerHelper.Info($"SpawnWeaponByPointId, WeaponId = {kGKELGJCHDC.HOHEFNPLCLH}, pointId = {MAPBNAFHLBB}");
		HDBDOJNLIMC dataById = LKPKEOCIFAI.OFGCGHJPACJ.GetDataById(MAPBNAFHLBB);
		LJPHMKHDDBJ mEOHIBDHJDK = Singleton<JAFOLEPKFME>.Instance.HCHCPPPHFMD(kGKELGJCHDC.HOHEFNPLCLH);
		Transform transform = ELMFNGIGAFA.CBAOPPPPHLO(dataById.CJNEODFGAGP);
		Vector3 oPADFCOKLIM = Vector3.zero;
		bool fNKJOCINKBI = true;
		if (transform != null)
		{
			oPADFCOKLIM = transform.position;
			fNKJOCINKBI = transform.localEulerAngles == Vector3.zero;
		}
		LNCNHLGJKMC(FGGOFDJBDKM, MAPBNAFHLBB, mEOHIBDHJDK, transform, oPADFCOKLIM, fNKJOCINKBI, (float)kGKELGJCHDC.DCLAJKEOCMC * 3f - 180f);
	}

	public void CHBHBEAHJBA(uint FGGOFDJBDKM, Dictionary<uint, uint> JLGMKBOHDAG)
	{
		SortedDictionary<uint, BIEKJCNGBCH> sortedDictionary = new SortedDictionary<uint, BIEKJCNGBCH>();
		foreach (KeyValuePair<uint, uint> item3 in JLGMKBOHDAG)
		{
			uint value = item3.Value;
			uint key = item3.Key;
			(uint, uint) tuple = Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(value);
			uint item = tuple.Item1;
			uint item2 = tuple.Item2;
			BIEKJCNGBCH value2 = new BIEKJCNGBCH(key, new LPOKFKHMMPO
			{
				OMPKIALFHKL = value,
				DJJLILLNKDF = item,
				NBJEJPIKNFM = item2,
				IECIINGBPCE = new KGLGPOBFABJ
				{
					OLHCEDOOEKK = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(),
					OGOCEOFAONF = 0u
				}
			});
			sortedDictionary.set_Item(key, value2);
		}
		if (!Singleton<FHBNACNALEO>.Instance.LDJPCIHIOFH.TryGetValue(FGGOFDJBDKM, out var value3))
		{
			return;
		}
		value3.IHGCCNLODPF.Clear();
		foreach (KeyValuePair<uint, BIEKJCNGBCH> item4 in sortedDictionary)
		{
			value3.IHGCCNLODPF.Add(item4.Key, item4.Value);
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.CDANDDCACOC(FGGOFDJBDKM, sortedDictionary);
	}

	public void OAOBFAJFBDP(uint FGGOFDJBDKM, GameObject HLIJHMHMDEA, GameObject CBNMHOOMGPI)
	{
		if (!(HLIJHMHMDEA == null) && !(CBNMHOOMGPI == null))
		{
			if (!LFDFFGCHFFN.ContainsKey(FGGOFDJBDKM))
			{
				LFDFFGCHFFN.Add(FGGOFDJBDKM, new List<GameObject>());
			}
			if (!MJILBPMHLMM.ContainsKey(FGGOFDJBDKM))
			{
				MJILBPMHLMM.Add(FGGOFDJBDKM, new List<GameObject>());
			}
			LFDFFGCHFFN.get_Item(FGGOFDJBDKM).Add(HLIJHMHMDEA);
			MJILBPMHLMM.get_Item(FGGOFDJBDKM).Add(CBNMHOOMGPI);
		}
	}

	public void AMMNNADFPOD(bool KGLHBNLBMMA)
	{
		DFHOKNMLNEA.KJKHOEOBEPE(KGLHBNLBMMA);
		GAKOGNJOLLG.KJKHOEOBEPE(KGLHBNLBMMA);
	}

	public GameObject JOKPIKKGACJ(uint FGGOFDJBDKM, OOEDOMCFFAM OKOHJMONMDH, string LJPPLDEANMA, GPDCPOHFKPD GAHAKGEJNBO, out (Vector3 position, Vector3 rotate) HIJDEHGBJNA)
	{
		HIJDEHGBJNA = (position: Vector3.zero, rotate: Vector3.zero);
		string hDMDHPJBBHP = string.Format(LJPPLDEANMA, OKOHJMONMDH.KLDKNABOGDF);
		GameObject gameObject = CAMANLKCIBJ(FGGOFDJBDKM, hDMDHPJBBHP);
		if (gameObject == null)
		{
			gameObject = Singleton<JIHMNDGPNMF>.Instance.PABFNFAAMEK(OKOHJMONMDH.KLDKNABOGDF, hDMDHPJBBHP);
			HIJDEHGBJNA = (position: gameObject.transform.position, rotate: gameObject.transform.eulerAngles);
			PIJEMJBMLBE.TryGetValue(FGGOFDJBDKM, out var value);
			if (value == null)
			{
				value = new List<GameObject>();
				PIJEMJBMLBE.Add(FGGOFDJBDKM, value);
			}
			value.Add(gameObject);
			MLJINPONJKF.set_Item(OKOHJMONMDH.AHIMLLJCLLP, gameObject);
		}
		gameObject.name = gameObject.name.Replace("(Clone)", "");
		gameObject.transform.SetParent(INBIMCAGHBC.transform, worldPositionStays: false);
		OCPKOJOMJJE.IBHLNCGFODE(gameObject, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
		CKKPHPHGJLO(gameObject, GAHAKGEJNBO, OKOHJMONMDH);
		return gameObject;
	}

	public void DOBDOECLNEJ(uint FGGOFDJBDKM, KOALNCOOKKG DKCCIKDMMLJ = null)
	{
		LBFLJAKKFNM dataById = LKPKEOCIFAI.PIFGBGAFOPC.GetDataById(ANFAJBAKEBN(), ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		if (DKCCIKDMMLJ == null)
		{
			foreach (KOALNCOOKKG item in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FCNNFCGKCED(FGGOFDJBDKM))
			{
				foreach (uint item2 in dataById.NKLOIHCAJOG)
				{
					item.BBEFGHMKJMN(item2);
				}
				foreach (uint item3 in dataById.ANIKJFPGFHO)
				{
					item.BGKHPFGFAFE(item3);
				}
			}
			return;
		}
		foreach (uint item4 in dataById.NKLOIHCAJOG)
		{
			DKCCIKDMMLJ.BBEFGHMKJMN(item4);
		}
		foreach (uint item5 in dataById.ANIKJFPGFHO)
		{
			DKCCIKDMMLJ.BGKHPFGFAFE(item5);
		}
	}

	public void MOCBAFNAEGF(uint FGGOFDJBDKM, JPHIEDAEGFF FPGEFLMBLHH)
	{
		if (DNFLDBFNHMI.TryGetValue(FGGOFDJBDKM, out var value))
		{
			FPGEFLMBLHH.GCOIBHGFMOC();
			if (value.Contains(FPGEFLMBLHH))
			{
				value.Remove(FPGEFLMBLHH);
			}
		}
	}

	private void FGJBANIBOHB()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.RoomDynamicFurnitureLoaded, EEFECIIHEOG);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.SwitchInteractBtn, JOLMNGADNMA);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnCommanderLoaded, ONBPEJIFFKH);
		Singleton<MessageSystemEx>.Instance.AddListener(5010u, JNNEEHDGNIL);
	}

	public void MKINMMJENFP(uint FGGOFDJBDKM, uint MAPBNAFHLBB)
	{
		FDDINJKFHHA fDDINJKFHHA = GGMEGBFNIAK(FGGOFDJBDKM, MAPBNAFHLBB);
		if (fDDINJKFHHA != null && AGILLPNPFDK.TryGetValue(FGGOFDJBDKM, out var value))
		{
			fDDINJKFHHA.GCOIBHGFMOC();
			value.Remove(fDDINJKFHHA);
		}
	}

	[IteratorStateMachine(typeof(HIGNMPKKEHD))]
	private IEnumerator MONOGBNKCNN(uint FGGOFDJBDKM)
	{
		//yield-return decompiler failed: Could not find currentField
		return new HIGNMPKKEHD(0)
		{
			_003C_003E4__this = this,
			roomId = FGGOFDJBDKM
		};
	}

	public void FHLMMPFMAIN(uint FGGOFDJBDKM)
	{
		if (!APBOMCDEKGM.ContainsKey(FGGOFDJBDKM))
		{
			APBOMCDEKGM.set_Item(FGGOFDJBDKM, MONOGBNKCNN(FGGOFDJBDKM));
			GameRoot.Instance.StartCoroutine(APBOMCDEKGM.get_Item(FGGOFDJBDKM));
		}
	}

	private void PNGALGJBKLF()
	{
		if (DOIAAKIFOEE.IMGCCKBNKIG(16u) != 0)
		{
			return;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.HBOGOAJHBLN(JMIBAFKJDJF: false);
		KODADNOCELN kODADNOCELN = null;
		foreach (IHHBMCADHEK item in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FPHNIPLIJBK())
		{
			if (item is KODADNOCELN kODADNOCELN2)
			{
				kODADNOCELN = kODADNOCELN2;
				break;
			}
		}
		if (PMFFIKHJPNN != null && PMFFIKHJPNN != kODADNOCELN)
		{
			PMFFIKHJPNN?.JKFOMDOOEEJ?.HBOGOAJHBLN(DEFDKNHGHEM: false);
		}
		kODADNOCELN?.JKFOMDOOEEJ.HBOGOAJHBLN(DEFDKNHGHEM: true);
		PMFFIKHJPNN = kODADNOCELN;
	}

	public uint ANFAJBAKEBN()
	{
		uint result = 0u;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
		{
			uint num = 0u;
			AOCNCHBALPK aOCNCHBALPK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.GOIMCNGCGPJ;
			if (aOCNCHBALPK != null)
			{
				num = aOCNCHBALPK.HLONONMPEDJ;
			}
			else
			{
				num = Singleton<ELCLECKEIGP>.Instance.BLKBCBEFNOD;
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isPartyReviewing)
				{
					num = Singleton<ELCLECKEIGP>.Instance.EKPEMAIIKLJ;
				}
			}
			FCHBBIOKNLE dataById = LKPKEOCIFAI.LPIFMKDHAAG.GetDataById(num, ignoreEmpty: true);
			if (dataById != null)
			{
				result = dataById.BDNMOJECJNO;
			}
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Amo3DSpecialPlot)
		{
			MAALHDENBAG dataById2 = LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(Singleton<BNCAOIBMLMO>.Instance.PNFGEJOBMDL);
			if (dataById2 != null)
			{
				result = dataById2.BDNMOJECJNO;
			}
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			MAALHDENBAG dataById3 = LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(Singleton<BNCAOIBMLMO>.Instance.EHOAAJOFOMF);
			if (dataById3 != null)
			{
				result = dataById3.BDNMOJECJNO;
			}
		}
		return result;
	}

	public void MFKKCPLCKEK(uint GLMHFKJLMDP, uint FGGOFDJBDKM, string HDMDHPJBBHP)
	{
		MLJINPONJKF.Remove(GLMHFKJLMDP);
		if (!PIJEMJBMLBE.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			if (null != value.get_Item(num) && value.get_Item(num).name == HDMDHPJBBHP)
			{
				value.RemoveAt(num);
			}
		}
	}

	public List<FFOKLPLMDBJ> DPBENOCFOBB(uint FGGOFDJBDKM)
	{
		List<FFOKLPLMDBJ> list = new List<FFOKLPLMDBJ>();
		if (DNFLDBFNHMI.ContainsKey(FGGOFDJBDKM))
		{
			foreach (JPHIEDAEGFF item in DNFLDBFNHMI.get_Item(FGGOFDJBDKM))
			{
				if (item.OJCCFPONFAC.OEEJMMKLOLE != 0)
				{
					FFOKLPLMDBJ fFOKLPLMDBJ = new FFOKLPLMDBJ();
					fFOKLPLMDBJ.OEEJMMKLOLE = item.OJCCFPONFAC.OEEJMMKLOLE;
					fFOKLPLMDBJ.HFECNFHCGGM = item.OJCCFPONFAC.GCOIMLPPGIH;
					fFOKLPLMDBJ.NDOJOCLFNJM = item.MAPBNAFHLBB;
					fFOKLPLMDBJ.DCLAJKEOCMC = item.AOCJKIDLGLN();
					fFOKLPLMDBJ.FPLPCCIOLMC();
					fFOKLPLMDBJ.FOIOJMIOPJE();
					list.Add(fFOKLPLMDBJ);
				}
			}
		}
		return list;
	}

	private void JOLMNGADNMA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PNGALGJBKLF();
	}

	private void JNNEEHDGNIL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((uint)DKMPBDOFJNA.NGKDJOAJPGD == 16)
		{
			IIMBPBCLGMM();
		}
	}

	public List<KGKELGJCHDC> OGFCAMCKKPF(uint FGGOFDJBDKM)
	{
		List<KGKELGJCHDC> list = new List<KGKELGJCHDC>();
		if (AGILLPNPFDK.ContainsKey(FGGOFDJBDKM))
		{
			foreach (FDDINJKFHHA item in AGILLPNPFDK.get_Item(FGGOFDJBDKM))
			{
				KGKELGJCHDC kGKELGJCHDC = new KGKELGJCHDC();
				kGKELGJCHDC.HOHEFNPLCLH = item.MEOHIBDHJDK.HOHEFNPLCLH;
				kGKELGJCHDC.NDOJOCLFNJM = item.MAPBNAFHLBB;
				kGKELGJCHDC.DCLAJKEOCMC = item.AOCJKIDLGLN();
				kGKELGJCHDC.FPLPCCIOLMC();
				kGKELGJCHDC.FOIOJMIOPJE();
				list.Add(kGKELGJCHDC);
			}
		}
		return list;
	}

	public bool OLDKOFAEHDK(uint FGGOFDJBDKM)
	{
		bool result = false;
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
		if (dataById == null || (dataById.DJGPIFCAILJ != 1 && dataById.DJGPIFCAILJ != 3))
		{
			return false;
		}
		FOGKDJMNAMG fOGKDJMNAMG = Singleton<ELCLECKEIGP>.Instance.AOIFEFKKPFO(FGGOFDJBDKM);
		foreach (uint item in LKPKEOCIFAI.AGKFOALJKCC.GetDataById(dataById.PKIOIDKPECP).HGDCIDANMCL)
		{
			KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(item);
			if (kOALNCOOKKG != null)
			{
				if (kOALNCOOKKG.DLKHPDFHMBP)
				{
					result = true;
					break;
				}
			}
			else if (fOGKDJMNAMG != null && fOGKDJMNAMG.GPENOCLDAFF.ContainsKey(item) && fOGKDJMNAMG.GPENOCLDAFF[item] != 0)
			{
				CONDFODNIPL dataById2 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(fOGKDJMNAMG.GPENOCLDAFF[item]);
				if (dataById2 != null && dataById2.MMHFDJOJMJC)
				{
					result = true;
					break;
				}
			}
			else if (LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item).MMHFDJOJMJC)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void NIAOHDEJAGB(uint FGGOFDJBDKM, JPHIEDAEGFF BPNAMLNEDMJ)
	{
		if (DNFLDBFNHMI.TryGetValue(FGGOFDJBDKM, out var value))
		{
			value.Add(BPNAMLNEDMJ);
			return;
		}
		DNFLDBFNHMI.Add(FGGOFDJBDKM, new List<JPHIEDAEGFF> { BPNAMLNEDMJ });
	}

	public void JEKEBOLLCPC(uint FGGOFDJBDKM, uint MAPBNAFHLBB)
	{
		JPHIEDAEGFF jPHIEDAEGFF = JNIBJBMMBMJ(FGGOFDJBDKM, MAPBNAFHLBB);
		if (jPHIEDAEGFF != null && DNFLDBFNHMI.TryGetValue(FGGOFDJBDKM, out var value))
		{
			jPHIEDAEGFF.GCOIBHGFMOC();
			value.Remove(jPHIEDAEGFF);
		}
	}

	public void GCPEAJFMMLN(JPHIEDAEGFF FPGEFLMBLHH, EHHOIKPPCHM OJCCFPONFAC, float CLALBDDEFAK = 0f)
	{
		FPGEFLMBLHH.PCMOOLMCOCH(OJCCFPONFAC, CLALBDDEFAK);
	}

	public int LEFFGHLJIFD(uint KKLDDNLAGHN, uint FCPGFIFHLFO = 0u, uint FGGOFDJBDKM = 0u)
	{
		if (FGGOFDJBDKM != 0 && !LobbyHelper.DKMMAMJLFPG(FGGOFDJBDKM))
		{
			return 0;
		}
		bool flag = true;
		if (FCPGFIFHLFO != 0 && FCPGFIFHLFO <= 999999)
		{
			flag = Singleton<KCCEOAPFOEH>.Instance.FAKIDMEIPPK(FCPGFIFHLFO);
			bool flag2 = Singleton<KCCEOAPFOEH>.Instance.KEKEBLKFNIA(FCPGFIFHLFO);
			if (!flag && !flag2)
			{
				return 0;
			}
			LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO);
			if (dataById != null && (dataById.JIIPDDKNOML == 1 || dataById.JIIPDDKNOML == 2) && dataById.PKIOIDKPECP != MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curSelFlowerRoomId)
			{
				return 0;
			}
		}
		bool flag3 = KODADNOCELN.DDJOICBAOMO(KKLDDNLAGHN);
		AGHCPJJAOJM dataById2 = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(KKLDDNLAGHN);
		if (dataById2 == null)
		{
			return 0;
		}
		if (flag3 && (flag || dataById2.LNPJBCONEJK) && dataById2.CDAKKNPHNLP)
		{
			if (LHFLAOONEJC(KKLDDNLAGHN, FCPGFIFHLFO))
			{
				return 1;
			}
			if (PCOOCOGAEDK(KKLDDNLAGHN, FCPGFIFHLFO))
			{
				if (KKLDDNLAGHN == 605)
				{
					return 3;
				}
				return 2;
			}
		}
		return 0;
	}

	public bool EMGIKBJLBPA()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyMap))
		{
			return false;
		}
		foreach (NGGBAOMODNK item in LKPKEOCIFAI.JIBMJKOPLEJ.GetList())
		{
			if (CFGOBPJGBEI(item.FDKMFJFIDEI))
			{
				return true;
			}
		}
		return false;
	}

	public bool PCOOCOGAEDK(uint KKLDDNLAGHN, uint FCPGFIFHLFO = 0u)
	{
		switch (KKLDDNLAGHN)
		{
		case 609u:
			return Singleton<OCOKBDONLOK>.Instance.CEACAKHIHKN;
		case 601u:
			return Singleton<BMJJNJKOHMM>.Instance.MAEHBIDPLCO(FCPGFIFHLFO);
		case 604u:
			return Singleton<ELCLECKEIGP>.Instance.MFLKGPCHLOG;
		case 605u:
			return Singleton<ELCLECKEIGP>.Instance.PNLJICBNFMO();
		case 615u:
			return Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM("Main/Lobby/LobbyMessageBoard/NewTodayMessage") > 0;
		case 801u:
			return Singleton<ELCLECKEIGP>.Instance.BBGNBEDPCNH();
		case 623u:
			return Singleton<ELCLECKEIGP>.Instance.FPNOLBJCOFD();
		case 632u:
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Normal)
			{
				return Singleton<ELCLECKEIGP>.Instance.PPDCAOMGABG() == 2;
			}
			return false;
		case 616u:
		{
			bool flag = GLJLMPLKPEK.BDHAHJPBOBF();
			bool flag2 = Singleton<ELCLECKEIGP>.Instance.FKFMFMJILNF(null) > 0;
			bool flag3 = Singleton<ELCLECKEIGP>.Instance.KFBHMFKFPKA(null) > 0;
			return flag | flag2 | flag3;
		}
		case 638u:
			return Singleton<EFGLCGLPMEC>.Instance.CCDGCFOPKKF();
		case 613u:
		case 614u:
		case 617u:
		case 618u:
		case 637u:
			return Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM(DIMDDAKHCEB.FLMLDFCNICE(FCPGFIFHLFO)) > 0;
		case 633u:
			return Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM("Main/Activity/MaylingProcurement") > 0;
		case 803u:
			return Singleton<ELCLECKEIGP>.Instance.LMMGEHEBNBH();
		default:
			return false;
		}
	}

	public uint IDPKIGAPKGD(uint MAPBNAFHLBB)
	{
		return Singleton<ELCLECKEIGP>.Instance.PIKIHLEAHAE(MAPBNAFHLBB)?.HFECNFHCGGM ?? Singleton<ELCLECKEIGP>.Instance.PEJCGLEIAJI(MAPBNAFHLBB)?.OEEJMMKLOLE ?? 0;
	}

	private bool GDIJNEGFJCO(KOALNCOOKKG ELMFNGIGAFA, KIFAHDCJPML JNDFOMBONDE, GPDCPOHFKPD GAHAKGEJNBO)
	{
		if (JNDFOMBONDE == null)
		{
			return false;
		}
		if (ELMFNGIGAFA == null)
		{
			return false;
		}
		if (GAHAKGEJNBO == null)
		{
			return false;
		}
		if (GAHAKGEJNBO.HKIAHPPIIPP && !GAHAKGEJNBO.BFNOJBBAEOP)
		{
			GAHAKGEJNBO.NKFIAPEPOBP(JNDFOMBONDE.ENJFAHGNLKK);
		}
		return true;
	}

	public void OPMFBEHBEMA(bool KGLHBNLBMMA)
	{
		JCLMCLNMAKE.KJKHOEOBEPE(KGLHBNLBMMA);
		BPKHPPEIBDM.KJKHOEOBEPE(KGLHBNLBMMA);
		INBIMCAGHBC.KJKHOEOBEPE(KGLHBNLBMMA);
		FLLCAMFFDPP.KJKHOEOBEPE(KGLHBNLBMMA);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.KIBOCMJGDOK(KGLHBNLBMMA);
	}

	public void LPIMNJPBBMK(uint GHBFIPLHELO, GPDCPOHFKPD GAHAKGEJNBO)
	{
		KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(GHBFIPLHELO);
		if (dataById == null)
		{
			return;
		}
		LEHLFIHMDPK dataById2 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById.PMCABJDFNDH);
		if (dataById2 != null)
		{
			KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(dataById2.ONFNKGIOIAH);
			if (kOALNCOOKKG == null)
			{
				LoggerHelper.Info("当前获取不到家具 id：" + dataById2.ONFNKGIOIAH + " gunId:" + GAHAKGEJNBO.GHOANJEJADK);
			}
			GDIJNEGFJCO(kOALNCOOKKG, dataById, GAHAKGEJNBO);
		}
	}

	public void CONKMLADLDH(uint FCPGFIFHLFO, uint MAPBNAFHLBB)
	{
		KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(FCPGFIFHLFO);
		if (kOALNCOOKKG != null)
		{
			IJFPNFPLPBF(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH, kOALNCOOKKG, MAPBNAFHLBB);
		}
	}

	public void KJEJBOBMFCC(FDDINJKFHHA FPGEFLMBLHH, LJPHMKHDDBJ MEOHIBDHJDK)
	{
		FPGEFLMBLHH.PCMOOLMCOCH(MEOHIBDHJDK);
	}

	public KGKELGJCHDC DHPBOGOMHLD(uint MAPBNAFHLBB)
	{
		FDDINJKFHHA fDDINJKFHHA = FGEMCFANFAG(MAPBNAFHLBB);
		if (fDDINJKFHHA == null)
		{
			return null;
		}
		KGKELGJCHDC kGKELGJCHDC = new KGKELGJCHDC();
		kGKELGJCHDC.HOHEFNPLCLH = fDDINJKFHHA.MEOHIBDHJDK.HOHEFNPLCLH;
		kGKELGJCHDC.NDOJOCLFNJM = fDDINJKFHHA.MAPBNAFHLBB;
		kGKELGJCHDC.DCLAJKEOCMC = fDDINJKFHHA.AOCJKIDLGLN();
		kGKELGJCHDC.FPLPCCIOLMC();
		kGKELGJCHDC.FOIOJMIOPJE();
		return kGKELGJCHDC;
	}

	private void PBMFKBCAFMG(uint FGGOFDJBDKM)
	{
		if (POGABBFPLML.TryGetValue(FGGOFDJBDKM, out var value))
		{
			Transform transform = value.transform.Find("staircase");
			Transform transform2 = value.transform.Find("staircase_slope");
			if (transform == null || transform2 == null)
			{
				return;
			}
			if (!LFDFFGCHFFN.ContainsKey(FGGOFDJBDKM))
			{
				LFDFFGCHFFN.Add(FGGOFDJBDKM, new List<GameObject>());
			}
			if (!MJILBPMHLMM.ContainsKey(FGGOFDJBDKM))
			{
				MJILBPMHLMM.Add(FGGOFDJBDKM, new List<GameObject>());
			}
			LFDFFGCHFFN.get_Item(FGGOFDJBDKM).Add(transform.gameObject);
			MJILBPMHLMM.get_Item(FGGOFDJBDKM).Add(transform2.gameObject);
		}
		FHFKBELNMAI(KIFOPLNBMNA: false);
	}

	public void FDFGGHPEJGN(uint FGGOFDJBDKM)
	{
		FHLMMPFMAIN(FGGOFDJBDKM);
		IFMEGGNPICA(FGGOFDJBDKM);
		foreach (KOALNCOOKKG item in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FCNNFCGKCED(FGGOFDJBDKM))
		{
			if (!item.NNDKKKIIBOH)
			{
				item.LCEFKAIFIOK();
			}
		}
	}

	public bool LHFLAOONEJC(uint KKLDDNLAGHN, uint FCPGFIFHLFO = 0u)
	{
		if (FCPGFIFHLFO != 0 && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.HMOPLIDHJCP(FCPGFIFHLFO))
		{
			return true;
		}
		switch (KKLDDNLAGHN)
		{
		case 801u:
			return Singleton<ELCLECKEIGP>.Instance.NILIEPDGPNB();
		case 612u:
			if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyMayling))
			{
				return BJGNDEHOJJF.MGDKPEOBAAL();
			}
			return false;
		case 632u:
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Normal)
			{
				return Singleton<ELCLECKEIGP>.Instance.PPDCAOMGABG() == 1;
			}
			return false;
		case 803u:
			return Singleton<ELCLECKEIGP>.Instance.IFCIBAHAFED();
		default:
			return false;
		}
	}

	public FDDINJKFHHA FGEMCFANFAG(uint MAPBNAFHLBB)
	{
		foreach (KeyValuePair<uint, List<FDDINJKFHHA>> item in AGILLPNPFDK)
		{
			foreach (FDDINJKFHHA item2 in item.Value)
			{
				if (item2.MAPBNAFHLBB == MAPBNAFHLBB)
				{
					return item2;
				}
			}
		}
		return null;
	}

	public override void DBACAELENFL()
	{
		base.DBACAELENFL();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GBMLOPPDCKN -= GBMLOPPDCKN;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MLFDDCJFJMM -= MLFDDCJFJMM;
		JPNOPOCODEK();
		foreach (KeyValuePair<uint, IEnumerator> item in APBOMCDEKGM)
		{
			GameRoot.Instance.StopCoroutine(item.Value);
		}
		APBOMCDEKGM.Clear();
		foreach (KeyValuePair<uint, GameObject> item2 in POGABBFPLML)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item2.Value);
		}
		POGABBFPLML.Clear();
	}

	public JNJGMKLLICE ICJDNNAOHBD(uint MAPBNAFHLBB)
	{
		JPHIEDAEGFF jPHIEDAEGFF = JBFBJMNODFO(MAPBNAFHLBB);
		if (jPHIEDAEGFF == null)
		{
			return null;
		}
		JNJGMKLLICE jNJGMKLLICE = new JNJGMKLLICE();
		jNJGMKLLICE.HFECNFHCGGM = jPHIEDAEGFF.OJCCFPONFAC.GCOIMLPPGIH;
		jNJGMKLLICE.NDOJOCLFNJM = jPHIEDAEGFF.MAPBNAFHLBB;
		jNJGMKLLICE.DCLAJKEOCMC = jPHIEDAEGFF.AOCJKIDLGLN();
		jNJGMKLLICE.FPLPCCIOLMC();
		jNJGMKLLICE.FOIOJMIOPJE();
		return jNJGMKLLICE;
	}

	private void IIMBPBCLGMM()
	{
		NJJPFLNOOFC.KJKHOEOBEPE(DOIAAKIFOEE.IMGCCKBNKIG(16u) == 0);
	}

	public void FHFKBELNMAI(bool KIFOPLNBMNA)
	{
		uint key = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
		if (LFDFFGCHFFN.TryGetValue(key, out var value))
		{
			foreach (GameObject item in value)
			{
				if (item != null)
				{
					item.KJKHOEOBEPE(!KIFOPLNBMNA);
				}
			}
		}
		if (!MJILBPMHLMM.TryGetValue(key, out var value2))
		{
			return;
		}
		foreach (GameObject item2 in value2)
		{
			if (item2 != null)
			{
				item2.KJKHOEOBEPE(KIFOPLNBMNA);
			}
		}
	}

	public void NGBLJKEDPKL(bool MDILLKKOJDO)
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.LNCBMKGEDDA(MDILLKKOJDO);
		KDLMDOKJEBF = MDILLKKOJDO;
	}

	public void IPKAMEFANOC(uint FGGOFDJBDKM)
	{
		if (!BIBLBAFNILJ.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return;
		}
		foreach (ELGFJLBOJMN item in value)
		{
			item.EJJINKKHECJ();
		}
	}

	public GameObject LMFLLHKJHOB(uint GLMHFKJLMDP)
	{
		MLJINPONJKF.TryGetValue(GLMHFKJLMDP, out var value);
		return value;
	}

	public JPHIEDAEGFF JBFBJMNODFO(uint MAPBNAFHLBB)
	{
		foreach (KeyValuePair<uint, List<JPHIEDAEGFF>> item in DNFLDBFNHMI)
		{
			foreach (JPHIEDAEGFF item2 in item.Value)
			{
				if (item2.MAPBNAFHLBB == MAPBNAFHLBB)
				{
					return item2;
				}
			}
		}
		return null;
	}

	public override void HDEEKGGDAHK()
	{
		base.HDEEKGGDAHK();
	}

	public void FKCMCNJMOMK(uint FGGOFDJBDKM, KOALNCOOKKG EMFLAKIJLKP, uint MAPBNAFHLBB)
	{
		uint num = 0u;
		uint num2 = 0u;
		uint num3 = 0u;
		JNJGMKLLICE jNJGMKLLICE = Singleton<ELCLECKEIGP>.Instance.PIKIHLEAHAE(MAPBNAFHLBB);
		if (jNJGMKLLICE == null)
		{
			FFOKLPLMDBJ fFOKLPLMDBJ = Singleton<ELCLECKEIGP>.Instance.PEJCGLEIAJI(MAPBNAFHLBB);
			if (fFOKLPLMDBJ == null)
			{
				JEKEBOLLCPC(FGGOFDJBDKM, MAPBNAFHLBB);
				return;
			}
			num = fFOKLPLMDBJ.HFECNFHCGGM;
			num2 = fFOKLPLMDBJ.DCLAJKEOCMC;
			num3 = fFOKLPLMDBJ.OEEJMMKLOLE;
		}
		else
		{
			num = jNJGMKLLICE.HFECNFHCGGM;
			num2 = jNJGMKLLICE.DCLAJKEOCMC;
		}
		HDBDOJNLIMC dataById = LKPKEOCIFAI.OFGCGHJPACJ.GetDataById(MAPBNAFHLBB);
		EHHOIKPPCHM oJCCFPONFAC = ((num3 == 0) ? Singleton<OCOKBDONLOK>.Instance.AHFJGHKCOEB(num) : Singleton<OCOKBDONLOK>.Instance.ICKJCAGKHFN(num3));
		Vector3 oPADFCOKLIM = Vector3.zero;
		Transform transform = EMFLAKIJLKP.CBAOPPPPHLO(dataById.CJNEODFGAGP);
		if (transform != null)
		{
			oPADFCOKLIM = transform.position;
		}
		GHNNMNBIHLN(FGGOFDJBDKM, MAPBNAFHLBB, oJCCFPONFAC, oPADFCOKLIM, (float)num2 * 3f - 180f);
	}

	private void EEFECIIHEOG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool flag = true;
		uint num = 0u;
		uint num2 = 0u;
		try
		{
			uint[] array = (uint[])DKMPBDOFJNA.NGKDJOAJPGD;
			num = array[0];
			num2 = array[1];
		}
		catch (Exception value)
		{
			flag = false;
			num = 0u;
			num2 = 0u;
			Console.WriteLine(value);
		}
		if (!flag)
		{
			return;
		}
		NBCKIMFGDHN dataById = LKPKEOCIFAI.FLPCOBADCDF.GetDataById(num2, ignoreEmpty: true);
		if (dataById == null || dataById.IEFEGJGGKMH.Length <= 0 || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(num2) == null)
		{
			return;
		}
		foreach (uint item in dataById.IEFEGJGGKMH)
		{
			KIFAHDCJPML dataById2 = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(item, ignoreEmpty: true);
			if (dataById2 != null)
			{
				BIEKJCNGBCH bIEKJCNGBCH = Singleton<FHBNACNALEO>.Instance.HHJLMCJMOFD(item);
				if (bIEKJCNGBCH != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.ILFCCCHKGHN(bIEKJCNGBCH.ODIOMGCMBHK.OMPKIALFHKL, num)?.NKFIAPEPOBP(dataById2.ENJFAHGNLKK);
				}
			}
		}
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		foreach (KeyValuePair<uint, List<FDDINJKFHHA>> item in AGILLPNPFDK)
		{
			for (int num = item.Value.Count - 1; num >= 0; num--)
			{
				item.Value.get_Item(num).Update();
			}
		}
		foreach (KeyValuePair<uint, List<ELGFJLBOJMN>> item2 in BIBLBAFNILJ)
		{
			for (int num2 = item2.Value.Count - 1; num2 >= 0; num2--)
			{
				item2.Value.get_Item(num2).Update();
			}
		}
		HDDDMCNHCHL();
	}

	private void ONBPEJIFFKH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ELPILDIJPIC(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
	}
}
