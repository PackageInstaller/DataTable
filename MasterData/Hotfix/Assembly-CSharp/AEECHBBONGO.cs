using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using MiniGames.Motorcycle;
using UnityEngine;

public class AEECHBBONGO
{
	[CompilerGenerated]
	private sealed class MMEFFNFFOLL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MotorcycleRoad road;

		public AEECHBBONGO _003C_003E4__this;

		private DNGDDNEFBIL _003CtrackPointByGroupData_003E5__2;

		private int _003Ccount_003E5__3;

		private IEnumerator<KeyValuePair<uint, Transform>> _003C_003E7__wrap3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE2*/;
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
				/*Error near IL_0002: Unknown opcode: 0xE2*/;
			}
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				AEECHBBONGO aEECHBBONGO = _003C_003E4__this;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					_003C_003E1__state = -3;
				}
				else
				{
					_003C_003E1__state = -1;
					TrackPointBindInfo componentInChildren = road.gameObject.GetComponentInChildren<TrackPointBindInfo>(includeInactive: true);
					if (!(componentInChildren != null))
					{
						goto IL_035d;
					}
					uint num2 = aEECHBBONGO.ADEKBKGCKLF.get_Item(aEECHBBONGO.LFLKNDMHBJJ).LIHMGAABBDM;
					_003CtrackPointByGroupData_003E5__2 = LKPKEOCIFAI.PIGKAONFLDN.GetDataById(num2);
					if (_003CtrackPointByGroupData_003E5__2 == null)
					{
						goto IL_0356;
					}
					_003Ccount_003E5__3 = 0;
					IOrderedEnumerable<KeyValuePair<uint, Transform>> orderedEnumerable = componentInChildren.pointDic.OrderBy((KeyValuePair<uint, Transform> kv) => kv.Value.position.z);
					_003C_003E7__wrap3 = orderedEnumerable.GetEnumerator();
					_003C_003E1__state = -3;
				}
				while (_003C_003E7__wrap3.MoveNext())
				{
					KeyValuePair<uint, Transform> current = _003C_003E7__wrap3.Current;
					uint key = current.Key;
					Transform value = current.Value;
					foreach (uint item in _003CtrackPointByGroupData_003E5__2.BJHIGAPDGBP)
					{
						if (road == null)
						{
							break;
						}
						KGCBLEMPGBI dataById = LKPKEOCIFAI.DKLDDJEIKEC.GetDataById(item);
						if (dataById.ALHBKKJKIEO != key)
						{
							continue;
						}
						if (dataById.PAPJDGEPNMB == 1)
						{
							MotorcycleObstacleBase motorcycleObstacleBase = aEECHBBONGO.DBHCMFMDKDK(item);
							if (motorcycleObstacleBase != null)
							{
								Vector3 position = value.transform.position + new Vector3(0f, 0.01f, 0f);
								motorcycleObstacleBase.transform.position = position;
								road.GDBEMOOOFOH(motorcycleObstacleBase);
								_003Ccount_003E5__3++;
							}
						}
						else if (dataById.PAPJDGEPNMB == 2)
						{
							MotorcycleRoadItem motorcycleRoadItem = aEECHBBONGO.MLNEGFMCBPD(item);
							if (motorcycleRoadItem != null)
							{
								Vector3 position2 = value.transform.position + new Vector3(0f, 0.01f, 0f);
								motorcycleRoadItem.transform.position = position2;
								road.AEBOEJCLMPB(motorcycleRoadItem);
								_003Ccount_003E5__3++;
							}
						}
						else if (dataById.PAPJDGEPNMB == 3)
						{
							MotorcycleTrapPoint motorcycleTrapPoint = aEECHBBONGO.CFCKLMLLAEM(item);
							if (motorcycleTrapPoint != null)
							{
								Vector3 position3 = value.transform.position + new Vector3(0f, 0.01f, 0f);
								motorcycleTrapPoint.transform.position = position3;
								road.HBDLLHPCLKP(motorcycleTrapPoint);
								_003Ccount_003E5__3++;
							}
						}
						else if (dataById.PAPJDGEPNMB == 4)
						{
							MotorcycleEnemyPoint motorcycleEnemyPoint = value.gameObject.GetComponent<MotorcycleEnemyPoint>();
							if (motorcycleEnemyPoint == null)
							{
								motorcycleEnemyPoint = value.gameObject.AddComponent<MotorcycleEnemyPoint>();
								motorcycleEnemyPoint.LPGHBBNLIFA(item);
							}
							motorcycleEnemyPoint.Reset();
							_003Ccount_003E5__3++;
						}
						break;
					}
					if (_003Ccount_003E5__3 >= 1)
					{
						_003Ccount_003E5__3 = 0;
						_003C_003E2__current = null;
						_003C_003E1__state = 1;
						return true;
					}
				}
				CFLOAMBEKHM();
				_003C_003E7__wrap3 = null;
				goto IL_0356;
				IL_035d:
				return false;
				IL_0356:
				_003CtrackPointByGroupData_003E5__2 = null;
				goto IL_035d;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		public MMEFFNFFOLL(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap3 != null)
			{
				_003C_003E7__wrap3.Dispose();
			}
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					CFLOAMBEKHM();
				}
			}
		}
	}

	private uint POMKJEALMOK;

	private List<KIMKCOLCINJ> ADEKBKGCKLF = new List<KIMKCOLCINJ>();

	private List<KIMKCOLCINJ> MAILHCAFGKG = new List<KIMKCOLCINJ>();

	private int LFLKNDMHBJJ;

	private int NOGGPBPALPD;

	private static float APANBMOBAPG = 216f;

	public static float FJNPJKFPAAG = 0f;

	public static float JLODJCEFOLD = -200f;

	public float NEEADPPGEAF;

	private float ANNIMOPLNMG;

	private GameObject CAHDFCCGOHB;

	private MotorcycleRoadStartTimeline DMLOJPHEFCP;

	public bool ILJLENLMHEA;

	private global::IEPNIGCHIGN<MotorcycleRoad> JADPNJAAINL;

	private FJLLGMIJKHI GLOLEALEOGP;

	private Queue<MotorcycleRoad> FKDFHEDBING = new Queue<MotorcycleRoad>();

	public HashSet<MotorcycleObstacle> OHKHENECJIH = new HashSet<MotorcycleObstacle>();

	private HashSet<MotorcycleRoadItem> EKBKNAACMOH = new HashSet<MotorcycleRoadItem>();

	public HashSet<MotorcycleObstacle> EKIPEMHHHAL = new HashSet<MotorcycleObstacle>();

	private bool FFIEBEGJLDK;

	private MotorcycleGameManager EEGFGMPPFMK => MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB;

	public void LPGHBBNLIFA(uint HNDIMIDKNJK)
	{
		JADPNJAAINL = new global::IEPNIGCHIGN<MotorcycleRoad>(EEGFGMPPFMK.roadRoot);
		GLOLEALEOGP = new FJLLGMIJKHI(new GameObject("ObstacleRoot").transform);
		POMKJEALMOK = HNDIMIDKNJK;
		foreach (uint item in LKPKEOCIFAI.HCNHHLAPGJP.GetDataById(POMKJEALMOK).BJHIGAPDGBP)
		{
			KIMKCOLCINJ dataById = LKPKEOCIFAI.AJMLMLHFDDD.GetDataById(item);
			ADEKBKGCKLF.Add(dataById);
		}
		NEEADPPGEAF = APANBMOBAPG * (float)(ADEKBKGCKLF.Count - 1) - FJNPJKFPAAG;
		uint num = LKPKEOCIFAI.EHHLMFOMGHO.ALKAGKDCOKN;
		if (num != 0)
		{
			foreach (uint item2 in LKPKEOCIFAI.HCNHHLAPGJP.GetDataById(num).BJHIGAPDGBP)
			{
				KIMKCOLCINJ dataById2 = LKPKEOCIFAI.AJMLMLHFDDD.GetDataById(item2);
				MAILHCAFGKG.Add(dataById2);
			}
		}
		DLKPDEJMJGI();
		FFIEBEGJLDK = false;
		NOGGPBPALPD = 0;
	}

	public void EDIEBDFEPGP(MotorcycleTrapPoint HPKJPPFEDDH)
	{
		GLOLEALEOGP.BCBFIPBDBGO(HPKJPPFEDDH.gameObject);
	}

	private MotorcycleRoadItem MLNEGFMCBPD(uint LGFOKKOLHMC)
	{
		LoggerHelper.Info("生成道具" + LGFOKKOLHMC);
		KGCBLEMPGBI dataById = LKPKEOCIFAI.DKLDDJEIKEC.GetDataById(LGFOKKOLHMC);
		if (dataById == null)
		{
			return null;
		}
		CABFBFIIAEI dataById2 = LKPKEOCIFAI.NGMIHLKFBEP.GetDataById(dataById.OEGCOMJLPNI);
		if (dataById2.BFMMMAJHFLP == 1 && MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.missionData.PAPJDGEPNMB != 2)
		{
			return null;
		}
		string text = dataById2.DHFDLIIJLKP;
		if (text == null)
		{
			return null;
		}
		if (!text.EndsWith(".prefab"))
		{
			text += ".prefab";
		}
		GameObject gameObject = GLOLEALEOGP.FFIDBACBGBP(text);
		if (gameObject == null)
		{
			return null;
		}
		MotorcycleRoadItem motorcycleRoadItem = gameObject.GetComponent<MotorcycleRoadItem>();
		if (motorcycleRoadItem == null)
		{
			motorcycleRoadItem = gameObject.AddComponent<MotorcycleRoadItem>();
		}
		motorcycleRoadItem.LPGHBBNLIFA(dataById.OEGCOMJLPNI);
		motorcycleRoadItem.Reset();
		EKBKNAACMOH.Add(motorcycleRoadItem);
		return motorcycleRoadItem;
	}

	public void Update()
	{
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState != BFDJKEOOMLC.Pause && !(EEGFGMPPFMK.player == null))
		{
			if (EEGFGMPPFMK.player.transform.position.z > APANBMOBAPG && CAHDFCCGOHB != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CAHDFCCGOHB);
				CAHDFCCGOHB = null;
			}
			if (EEGFGMPPFMK.player.transform.position.z > ANNIMOPLNMG - APANBMOBAPG)
			{
				IFEAOECOPKC();
			}
			if (FKDFHEDBING.Count > 0 && EEGFGMPPFMK.player.transform.position.z > FKDFHEDBING.Peek().transform.position.z + APANBMOBAPG * 2f)
			{
				PAJOJLADIOF(FKDFHEDBING.Dequeue());
			}
		}
	}

	public void LEEFMIMLLMN()
	{
		if (DMLOJPHEFCP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(DMLOJPHEFCP.gameObject);
			DMLOJPHEFCP = null;
			ILJLENLMHEA = false;
		}
	}

	public void OMKJKPIFGMI(MotorcycleRoadItem DAMOJHHMHIG)
	{
		GLOLEALEOGP.BCBFIPBDBGO(DAMOJHHMHIG.gameObject);
		EKBKNAACMOH.Remove(DAMOJHHMHIG);
	}

	private void HAGECJFGIBF()
	{
		string text = LKPKEOCIFAI.EHHLMFOMGHO.MJFHENOACID;
		if (!text.EndsWith(".prefab"))
		{
			text += ".prefab";
		}
		CAHDFCCGOHB = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(text, MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.roadRoot);
		string lJOKKHADJFE = "Assets/ArtsResource/MNgame/MNgame_Motorcycle/Scene/MNgame_motorcycle01/Timeline_Motorcycle_Start/Timeline_Motorcycle_Start.prefab";
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.roadRoot);
		DMLOJPHEFCP = gameObject.GetComponent<MotorcycleRoadStartTimeline>();
		if (DMLOJPHEFCP != null)
		{
			DMLOJPHEFCP.LPGHBBNLIFA(MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player);
			ILJLENLMHEA = true;
		}
	}

	private MotorcycleObstacleBase DBHCMFMDKDK(uint LGFOKKOLHMC)
	{
		LoggerHelper.Info("生成障碍物" + LGFOKKOLHMC);
		KGCBLEMPGBI dataById = LKPKEOCIFAI.DKLDDJEIKEC.GetDataById(LGFOKKOLHMC);
		if (dataById == null)
		{
			return null;
		}
		IPBLKOIOJKI dataById2 = LKPKEOCIFAI.BNCDHKMFDHN.GetDataById(dataById.OEGCOMJLPNI);
		string text = dataById2.DHFDLIIJLKP;
		if (text == null)
		{
			return null;
		}
		if (!text.EndsWith(".prefab"))
		{
			text += ".prefab";
		}
		GameObject gameObject = GLOLEALEOGP.FFIDBACBGBP(text);
		if (gameObject == null)
		{
			return null;
		}
		if (dataById2.PAPJDGEPNMB == 1)
		{
			MotorcycleObstacle motorcycleObstacle = gameObject.GetComponent<MotorcycleObstacle>();
			if (motorcycleObstacle == null)
			{
				motorcycleObstacle = gameObject.AddComponent<MotorcycleObstacle>();
			}
			motorcycleObstacle.LPGHBBNLIFA(dataById.OEGCOMJLPNI);
			gameObject.name = $"Obstacle-{dataById2.IHCHOJFOAAJ}";
			motorcycleObstacle.Reset();
			OHKHENECJIH.Add(motorcycleObstacle);
			if (dataById2.MOMBAJODEDN != 0)
			{
				EKIPEMHHHAL.Add(motorcycleObstacle);
			}
			return motorcycleObstacle;
		}
		if (dataById2.PAPJDGEPNMB == 2)
		{
			MotorcycleObstacleGroup motorcycleObstacleGroup = gameObject.GetComponent<MotorcycleObstacleGroup>();
			if (motorcycleObstacleGroup == null)
			{
				motorcycleObstacleGroup = gameObject.AddComponent<MotorcycleObstacleGroup>();
				motorcycleObstacleGroup.LPGHBBNLIFA(dataById.OEGCOMJLPNI);
			}
			gameObject.name = $"ObstacleGroup-{dataById2.IHCHOJFOAAJ}";
			motorcycleObstacleGroup.Reset();
			{
				foreach (MotorcycleObstacle obstacle in motorcycleObstacleGroup.obstacles)
				{
					OHKHENECJIH.Add(obstacle);
					if (obstacle.obstacleConfig != null && obstacle.obstacleConfig.MOMBAJODEDN != 0)
					{
						EKIPEMHHHAL.Add(obstacle);
					}
				}
				return motorcycleObstacleGroup;
			}
		}
		LoggerHelper.Error("MotorcycleTrackGeneration.GetObstacleGo: unknown trackPointId " + LGFOKKOLHMC);
		return null;
	}

	private MotorcycleTrapPoint CFCKLMLLAEM(uint LGFOKKOLHMC)
	{
		KGCBLEMPGBI dataById = LKPKEOCIFAI.DKLDDJEIKEC.GetDataById(LGFOKKOLHMC);
		if (dataById == null)
		{
			return null;
		}
		uint num = dataById.OEGCOMJLPNI;
		PDMIFAEHPKD dataById2 = LKPKEOCIFAI.CEJBLEFHLPB.GetDataById(num);
		if (dataById2 == null)
		{
			return null;
		}
		string text = dataById2.PNCEEJFJPPN;
		if (text == null)
		{
			return null;
		}
		if (!text.EndsWith(".prefab"))
		{
			text += ".prefab";
		}
		GameObject gameObject = GLOLEALEOGP.FFIDBACBGBP(text);
		if (gameObject == null)
		{
			return null;
		}
		MotorcycleTrapPoint motorcycleTrapPoint = gameObject.GetComponent<MotorcycleTrapPoint>();
		if (motorcycleTrapPoint == null)
		{
			motorcycleTrapPoint = gameObject.AddComponent<MotorcycleTrapPoint>();
			motorcycleTrapPoint.LPGHBBNLIFA(num);
		}
		motorcycleTrapPoint.Reset();
		return motorcycleTrapPoint;
	}

	private void DLKPDEJMJGI()
	{
		HAGECJFGIBF();
		IFEAOECOPKC();
		IFEAOECOPKC();
	}

	private string OIDCMPBLMJO(uint LHEJKNAMILE, out NECJOELNKIJ LDNPLOLLIHF)
	{
		LDNPLOLLIHF = LKPKEOCIFAI.OFBLFCMIBCD.GetDataById(LHEJKNAMILE);
		if (LDNPLOLLIHF == null)
		{
			return null;
		}
		return LDNPLOLLIHF.DHFDLIIJLKP;
	}

	public void DBKDPMLMFKP(MotorcycleObstacleBase PJIBLJBPEAO)
	{
		GLOLEALEOGP.BCBFIPBDBGO(PJIBLJBPEAO.gameObject);
		if (PJIBLJBPEAO is MotorcycleObstacle item)
		{
			OHKHENECJIH.Remove(item);
			EKIPEMHHHAL.Remove(item);
		}
		else
		{
			if (!(PJIBLJBPEAO is MotorcycleObstacleGroup motorcycleObstacleGroup))
			{
				return;
			}
			foreach (MotorcycleObstacle obstacle in motorcycleObstacleGroup.obstacles)
			{
				OHKHENECJIH.Remove(obstacle);
				EKIPEMHHHAL.Remove(obstacle);
			}
		}
	}

	public void FKOHMBGDKNM(Character KNKKOKLLMCC, float GPFGOBALKKM)
	{
		foreach (MotorcycleRoadItem item in EKBKNAACMOH)
		{
			if (Vector3.Distance(KNKKOKLLMCC.transform.position, item.transform.position) <= GPFGOBALKKM)
			{
				item.MMIEGEIHKCB(KNKKOKLLMCC);
			}
		}
	}

	private MotorcycleRoad PBOELHANCOP(int JFDBEBMJNEE)
	{
		string text = null;
		KIMKCOLCINJ kIMKCOLCINJ = null;
		if (!FFIEBEGJLDK)
		{
			if (ADEKBKGCKLF.Count > 0 && JFDBEBMJNEE < ADEKBKGCKLF.Count)
			{
				kIMKCOLCINJ = ADEKBKGCKLF.get_Item(JFDBEBMJNEE);
				text = OIDCMPBLMJO(kIMKCOLCINJ.LMCOACNPLMM, out var _);
			}
		}
		else if (MAILHCAFGKG.Count > 0)
		{
			int index = NOGGPBPALPD % MAILHCAFGKG.Count;
			kIMKCOLCINJ = MAILHCAFGKG.get_Item(index);
			text = OIDCMPBLMJO(kIMKCOLCINJ.LMCOACNPLMM, out var _);
		}
		if (text == null)
		{
			return null;
		}
		if (!text.EndsWith(".prefab"))
		{
			text += ".prefab";
		}
		MotorcycleRoad motorcycleRoad = JADPNJAAINL.FFIDBACBGBP(text);
		motorcycleRoad.LPGHBBNLIFA(kIMKCOLCINJ, text);
		return motorcycleRoad;
	}

	[IteratorStateMachine(typeof(MMEFFNFFOLL))]
	private IEnumerator EPKMEHJOCCP(MotorcycleRoad JCKDLFGIGJJ)
	{
		//yield-return decompiler failed: Could not find currentField
		return new MMEFFNFFOLL(0)
		{
			_003C_003E4__this = this,
			road = JCKDLFGIGJJ
		};
	}

	private void IFEAOECOPKC()
	{
		if (LFLKNDMHBJJ >= ADEKBKGCKLF.Count && !FFIEBEGJLDK)
		{
			FFIEBEGJLDK = true;
			MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.FOEBANLEGGM();
		}
		MotorcycleRoad motorcycleRoad = PBOELHANCOP(LFLKNDMHBJJ);
		if (!(motorcycleRoad == null))
		{
			motorcycleRoad.transform.position = new Vector3(0f, 0f, ANNIMOPLNMG);
			ANNIMOPLNMG += APANBMOBAPG;
			FKDFHEDBING.Enqueue(motorcycleRoad);
			if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState != BFDJKEOOMLC.Finish)
			{
				MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.StartCoroutine(EPKMEHJOCCP(motorcycleRoad));
			}
			if (FFIEBEGJLDK)
			{
				NOGGPBPALPD++;
			}
			else
			{
				LFLKNDMHBJJ++;
			}
		}
	}

	private void PAJOJLADIOF(MotorcycleRoad JCKDLFGIGJJ)
	{
		JCKDLFGIGJJ.LGDMNNBMMDD();
		JADPNJAAINL.BCBFIPBDBGO(JCKDLFGIGJJ);
	}

	public MotorcycleRoad BHBIOIKDEHA()
	{
		if (EEGFGMPPFMK.player == null)
		{
			return null;
		}
		foreach (MotorcycleRoad item in FKDFHEDBING)
		{
			if (EEGFGMPPFMK.player.transform.position.z >= item.transform.position.z && EEGFGMPPFMK.player.transform.position.z <= item.transform.position.z + APANBMOBAPG)
			{
				return item;
			}
		}
		return null;
	}

	public void MHEEICBDOEE()
	{
		JADPNJAAINL.GCOIBHGFMOC();
		GLOLEALEOGP.GCOIBHGFMOC();
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CAHDFCCGOHB);
	}

	public void JNJLNGPDGPE(float EKANEBPKGMP)
	{
		ANNIMOPLNMG -= EKANEBPKGMP;
		foreach (MotorcycleRoad item in FKDFHEDBING)
		{
			Vector3 position = item.transform.position;
			position.z -= EKANEBPKGMP;
			item.transform.position = position;
		}
		foreach (MotorcycleObstacle item2 in OHKHENECJIH)
		{
			Vector3 position2 = item2.transform.position;
			position2.z -= EKANEBPKGMP;
			item2.transform.position = position2;
		}
		foreach (MotorcycleRoadItem item3 in EKBKNAACMOH)
		{
			Vector3 position3 = item3.transform.position;
			position3.z -= EKANEBPKGMP;
			item3.transform.position = position3;
		}
	}
}
