using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace IWanna;

[Serializable]
public class IWannaStage : StageBase, global::CFCGMJDLKLG<KFLKNPJDEMJ>
{
	[CompilerGenerated]
	private sealed class AFMBPNBKKHK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)(*(sbyte*)(nint)/*Error near IL_0004: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)(*(sbyte*)(nint)/*Error near IL_0004: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public AFMBPNBKKHK(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				return false;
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
	}

	private uint stageId = 1001u;

	public IWannaStageSaveContext SaveContext;

	public uint StageId => stageId;

	public PIFEFKIGMGN Context => mStageDB.FFIDBACBGBP<object>("STAGE_USERDATA") as PIFEFKIGMGN;

	public new DEOIBHBBLMJ StageDB
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public override void IEONIJGJMNH()
	{
		SaveContext = IWannaGameSave.Instance.AGLDLKEJFPJ(stageId);
	}

	public override void GKEEEMCJHEG(object LCHDHKPOFMB)
	{
		base.GKEEEMCJHEG(LCHDHKPOFMB);
		stageId = Context.PAPNJOHELJJ;
		StageDB.JHAGODECEDK("STAGE_PORTAL_CONTAINER", new Dictionary<int, CEIEPIKOOPF>());
		StageDB.GADGCNEMIBJ("STAGE_GOLD_POINT", 0);
		StageDB.GADGCNEMIBJ("STAGE_PLAYER_FAKE_MAPTILE_ID", -1);
	}

	public override void FNIOKFFFLFH()
	{
		base.FNIOKFFFLFH();
		SaveContext.GDFIIIIBNKO();
	}

	public override void EJLNKDONNKI()
	{
	}

	public static IWannaStage DOEAHBKNDEB(PIFEFKIGMGN FGFDEEDIBAO)
	{
		return AJHAJPBFAOM.IMEHFOJFKKB.DOEAHBKNDEB<IWannaStage>(FGFDEEDIBAO);
	}

	[IteratorStateMachine(typeof(AFMBPNBKKHK))]
	public override IEnumerator ICGJEAKGOKI()
	{
		//yield-return decompiler failed: Could not find currentField
		return new AFMBPNBKKHK(0);
	}

	public override void OKLKJLAPMGP()
	{
		HashSet<Actor> hashSet = MBBBKJALPHC.IMEHFOJFKKB.HHLOKJNMMKA(JCBJLMJPPFG.IWannaFakeMapTile);
		if (hashSet != null)
		{
			IWannaPlayerActor wannaPlayerActor = StageDB.FFIDBACBGBP<IWannaPlayerActor>("STAGE_PLAYER_ACTOR");
			if (wannaPlayerActor != null)
			{
				bool flag = false;
				foreach (Actor item in hashSet)
				{
					if (Vector2.Distance(wannaPlayerActor.transform.position, item.transform.position) < 0.5f)
					{
						IWannaFakeMapTileBlackboard wannaFakeMapTileBlackboard = (item as IWannaFakeMapTileActor).LIDAOPJEMCN<IWannaFakeMapTileBlackboard>();
						StageDB.GADGCNEMIBJ("STAGE_PLAYER_FAKE_MAPTILE_ID", (int)wannaFakeMapTileBlackboard.FadeTag);
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					StageDB.GADGCNEMIBJ("STAGE_PLAYER_FAKE_MAPTILE_ID", -1);
				}
			}
		}
		if (!FNOAEGPOJKD.DACLIKOLMJC)
		{
			IWannaGameSave.Instance.GameSave.HEIHNKPOBIP(Time.deltaTime);
		}
	}

	public StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		return HHCMIDJONGF(stageId, JDNMKPCKAOB);
	}

	public override void KAGOHILGKCA()
	{
		MBBBKJALPHC.IMEHFOJFKKB.OBGCFJLCNPG();
		CEGJEFDDHMG.IMEHFOJFKKB.IAJGGHJLMAD();
		LLFGBDBOFJL.IMEHFOJFKKB.NIJCKENBIHJ();
		UnityEngine.Object.DestroyImmediate(Context.FLPIEJAFENE.gameObject);
		UnityEngine.Object.DestroyImmediate(Context.IAGBMBEDEGG.gameObject);
		UnityEngine.Object.DestroyImmediate(Context.DJOMCMALKNC.gameObject);
		UnityEngine.Object.DestroyImmediate(Context.LFCNCMBIFOC.gameObject);
	}

	public static StringBuilder HHCMIDJONGF(uint PAPNJOHELJJ, JMCDNJHENIL JDNMKPCKAOB, string PAAGLONIKFI = "")
	{
		/*Error: Read out of bounds.*/;
	}

	public void IDFLDEACODM(KFLKNPJDEMJ JDNMKPCKAOB, bool KAKPGKPKHFL = false)
	{
	}

	public void CEKGDKGPEMF()
	{
		HashSet<Actor> hashSet = MBBBKJALPHC.IMEHFOJFKKB.HHLOKJNMMKA(JCBJLMJPPFG.IWannaFakeMapTile);
		if (hashSet == null)
		{
			return;
		}
		IWannaPlayerActor wannaPlayerActor = StageDB.FFIDBACBGBP<IWannaPlayerActor>("STAGE_PLAYER_ACTOR");
		if (!(wannaPlayerActor != null))
		{
			return;
		}
		bool flag = false;
		int num = 0;
		foreach (Actor item in hashSet)
		{
			if (Vector2.Distance(wannaPlayerActor.transform.position, item.transform.position) < 0.5f)
			{
				IWannaFakeMapTileBlackboard wannaFakeMapTileBlackboard = (item as IWannaFakeMapTileActor).LIDAOPJEMCN<IWannaFakeMapTileBlackboard>();
				StageDB.GADGCNEMIBJ("STAGE_PLAYER_FAKE_MAPTILE_ID", (int)wannaFakeMapTileBlackboard.FadeTag);
				num = (int)wannaFakeMapTileBlackboard.FadeTag;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			StageDB.GADGCNEMIBJ("STAGE_PLAYER_FAKE_MAPTILE_ID", -1);
		}
		foreach (Actor item2 in hashSet)
		{
			if ((item2 as IWannaFakeMapTileActor).LIDAOPJEMCN<IWannaFakeMapTileBlackboard>().FadeTag == num)
			{
				GGCJKBNEGDI gGCJKBNEGDI = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<GGCJKBNEGDI>();
				gGCJKBNEGDI.FBBPCGMLHKK = true;
				gGCJKBNEGDI.EPLGPPIICMC = flag;
				item2.MLPLHOKHBLE(gGCJKBNEGDI);
			}
			else
			{
				GGCJKBNEGDI gGCJKBNEGDI2 = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<GGCJKBNEGDI>();
				gGCJKBNEGDI2.FBBPCGMLHKK = true;
				gGCJKBNEGDI2.EPLGPPIICMC = false;
				item2.MLPLHOKHBLE(gGCJKBNEGDI2);
			}
		}
	}

	public static void FHPNPHLHFCB(bool CNGDKBAHIJF)
	{
		IWannaStage wannaStage = AJHAJPBFAOM.IMEHFOJFKKB.BPMPMKBOPDJ as IWannaStage;
		if (wannaStage is GIODFHCBMOE)
		{
			GIODFHCBMOE.FHPNPHLHFCB(CNGDKBAHIJF);
		}
		else if (wannaStage is LPPHHODMGEH)
		{
			LPPHHODMGEH.FHPNPHLHFCB(CNGDKBAHIJF);
		}
	}

	public override void KNAGPCLLBGH()
	{
		base.KNAGPCLLBGH();
		StageDB.JHAGODECEDK("STAGE_PORTAL_CONTAINER", new Dictionary<int, CEIEPIKOOPF>());
		StageDB.GADGCNEMIBJ("STAGE_GOLD_POINT", 0);
		StageDB.GADGCNEMIBJ("STAGE_PLAYER_FAKE_MAPTILE_ID", -1);
	}

	protected Vector3 NAEOPEMABGD(Vector3 FPCBBCBABEO)
	{
		if (!SaveContext.IsEntered)
		{
			return FPCBBCBABEO;
		}
		KEEPOPCNBAL lastSavePointStage = IWannaGameSave.Instance.GameSave.LastSavePointStage;
		if (lastSavePointStage.GICFPAGICGE != StageId)
		{
			return FPCBBCBABEO;
		}
		IWannaActorBase wannaActorBase = MBBBKJALPHC.IMEHFOJFKKB.IHLMGPCNGDN<IWannaActorBase>(lastSavePointStage.DMJJLPCJBPG);
		if (wannaActorBase == null)
		{
			return FPCBBCBABEO;
		}
		return wannaActorBase.transform.position;
	}
}
