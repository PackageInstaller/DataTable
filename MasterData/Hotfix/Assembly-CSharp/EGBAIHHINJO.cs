using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using ProtoCsmsg;
using UnityEngine;

public class EGBAIHHINJO : FCLKCDJPPHF
{
	[CompilerGenerated]
	private sealed class DNHMCECJFGO
	{
		public bool waitOpen;

		internal void MLECCNJAGHB()
		{
			waitOpen = false;
		}

		public DNHMCECJFGO()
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

	[CompilerGenerated]
	private sealed class BLMACMAGACE : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EGBAIHHINJO _003C_003E4__this;

		private DNHMCECJFGO _003C_003E8__1;

		private INPHGBFBBLC _003CenemyGroup_003E5__2;

		private MIJGPIOECCC _003CplayerGroup_003E5__3;

		private BCBCGBMKDHJ _003CgunGroupItem_003E5__4;

		private OGKMALGAPJJ _003CenemyGroupItem_003E5__5;

		private KANCDGPDJMG _003CmapNodeItem_003E5__6;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Expected I8, but got I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(long*)(nint)/*Error near IL_0004: Stack underflow*/ = ((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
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
				//IL_0004: Expected I8, but got I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(long*)(nint)/*Error near IL_0004: Stack underflow*/ = ((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public BLMACMAGACE(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			EGBAIHHINJO eGBAIHHINJO = _003C_003E4__this;
			Vector3 fMNEIAPBPMC;
			Vector3 fMNEIAPBPMC2;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CenemyGroup_003E5__2 = Singleton<EJNANJKMKOA>.Instance.FKNMCKGCBDP(eGBAIHHINJO.OMHKNCEOJCI.AOOILNFMBNF);
				_003CplayerGroup_003E5__3 = Singleton<EJNANJKMKOA>.Instance.MKFFJFGCEEI(eGBAIHHINJO.OMHKNCEOJCI.PIIFNEGIGBD);
				_003CgunGroupItem_003E5__4 = eGBAIHHINJO.DOOKDDOEPED.MGGFPGCCHNP(eGBAIHHINJO.OMHKNCEOJCI.PIIFNEGIGBD);
				_003CenemyGroupItem_003E5__5 = eGBAIHHINJO.DOOKDDOEPED.DIAGAOKBDGE(eGBAIHHINJO.OMHKNCEOJCI.AOOILNFMBNF);
				_003CmapNodeItem_003E5__6 = eGBAIHHINJO.DOOKDDOEPED.IBHEAHNHIII(_003CplayerGroup_003E5__3.AEDEGIPMMPG.OMLLHNECHED);
				_003CgunGroupItem_003E5__4.ENIHHPLPMDL.CKGHHNDNFOJ(eGBAIHHINJO.OMHKNCEOJCI.AIAFMIHKIAJ);
				eGBAIHHINJO.DOOKDDOEPED.MEOKELBDCLP(_003CmapNodeItem_003E5__6.MAPBNAFHLBB);
				goto IL_0106;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0106;
			case 2:
			{
				_003C_003E1__state = -1;
				_003CgunGroupItem_003E5__4.JGEMELOJJOJ();
				_003CenemyGroupItem_003E5__5.JGEMELOJJOJ();
				DHFFBIKGGHF dataById = LKPKEOCIFAI.KHJOKHNKAKK.GetDataById(_003CenemyGroup_003E5__2.HDEKOGOEOCI);
				if (dataById.FGFDEEDIBAO != 0 && _003CenemyGroup_003E5__2.EOOIAAJDIFK != 1 && _003CplayerGroup_003E5__3.OMDOIKFEDDI != 0)
				{
					eGBAIHHINJO.DOOKDDOEPED.HDKNIIKNKLA(_003CenemyGroup_003E5__2.AEDEGIPMMPG.OMLLHNECHED);
					HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.FGFDEEDIBAO);
					StageOther fAGMGGJEEDO = new StageOther
					{
						GuildwarSearch = new NAHGBHLIDEN
						{
							LMCKFHOGJDO = Singleton<EJNANJKMKOA>.Instance.GHOMCJMOENJ,
							NLCNMFGLMJJ = eGBAIHHINJO.OMHKNCEOJCI.PIIFNEGIGBD,
							JMMBCAFFMFE = eGBAIHHINJO.OMHKNCEOJCI.AOOILNFMBNF
						}
					};
					Singleton<FBMILMFLJFI>.Instance.EGGFLAJIGLM(dataById2, null, GOLHHIBEAII: false, fAGMGGJEEDO);
					break;
				}
				_003C_003E8__1 = new DNHMCECJFGO();
				_003C_003E8__1.waitOpen = true;
				ACMFMDJGDPE.BKPLKJOOCCK lCHDHKPOFMB = new ACMFMDJGDPE.BKPLKJOOCCK
				{
					PKDHIGMHEEB = !eGBAIHHINJO.OMHKNCEOJCI.JNKANHMDDHA,
					LEBGHLNENGK = _003CplayerGroup_003E5__3,
					IOHGPCEDBGC = _003CenemyGroup_003E5__2,
					AIAFMIHKIAJ = eGBAIHHINJO.OMHKNCEOJCI.AIAFMIHKIAJ
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarFastBattleDialog, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
				{
					_003C_003E8__1.waitOpen = false;
				});
				goto IL_03bf;
			}
			case 3:
				{
					_003C_003E1__state = -1;
					goto IL_03bf;
				}
				IL_0106:
				if (eGBAIHHINJO.DOOKDDOEPED.AEJBGOHKEGK)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				fMNEIAPBPMC = _003CmapNodeItem_003E5__6.PAIHHHELGBN();
				fMNEIAPBPMC2 = _003CmapNodeItem_003E5__6.PGCGKKDPFNN();
				for (int num2 = 0; num2 < eGBAIHHINJO.OMHKNCEOJCI.AIAFMIHKIAJ.Count; num2++)
				{
					eGBAIHHINJO.DOOKDDOEPED.MGGFPGCCHNP(eGBAIHHINJO.OMHKNCEOJCI.AIAFMIHKIAJ.get_Item(num2))?.DEKELNKJBHE(_003CenemyGroupItem_003E5__5);
				}
				eGBAIHHINJO.DOOKDDOEPED.FAOPJNDBDKB(_003CmapNodeItem_003E5__6.EEKCMCJPGJK());
				eGBAIHHINJO.KIOIBELLMGP(new ANKKIJJJMLD
				{
					LOCJHIDHKLI = new List<NHBONKELLDN>
					{
						new LBOKLDJCLPD
						{
							LHNLBNABPBD = _003CgunGroupItem_003E5__4,
							KBMIOPOODDH = _003CgunGroupItem_003E5__4.DIGBPALPCIE(),
							FMNEIAPBPMC = fMNEIAPBPMC,
							MKLGCENPBKL = eGBAIHHINJO.AKBKFBAKANH
						},
						new LBOKLDJCLPD
						{
							LHNLBNABPBD = _003CenemyGroupItem_003E5__5,
							KBMIOPOODDH = _003CenemyGroupItem_003E5__5.DIGBPALPCIE(),
							FMNEIAPBPMC = fMNEIAPBPMC2,
							MKLGCENPBKL = eGBAIHHINJO.AKBKFBAKANH
						}
					}
				});
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
				IL_03bf:
				if (_003C_003E8__1.waitOpen)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				}
				_003C_003E8__1 = null;
				break;
			}
			return false;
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

	private CIGDHILAIAL OMHKNCEOJCI;

	private IEnumerator CALAGKJPPDG;

	private float AKBKFBAKANH = 0.2f;

	public override void MHEEICBDOEE()
	{
		CALAGKJPPDG = null;
	}

	public override void Update(float PHLIBECGKMO)
	{
		if (!CALAGKJPPDG.MoveNext())
		{
			HHJFKIFEALP();
		}
	}

	[IteratorStateMachine(typeof(BLMACMAGACE))]
	private IEnumerator FFNMEJFGEAJ()
	{
		//yield-return decompiler failed: Could not find currentField
		return new BLMACMAGACE(0)
		{
			_003C_003E4__this = this
		};
	}

	public override void DGFCIHCNDKP()
	{
		CALAGKJPPDG = FFNMEJFGEAJ();
	}

	protected override void LFKEJNDEGJI(NHBONKELLDN DMLAAAJAFLL)
	{
		OMHKNCEOJCI = DMLAAAJAFLL as CIGDHILAIAL;
	}
}
