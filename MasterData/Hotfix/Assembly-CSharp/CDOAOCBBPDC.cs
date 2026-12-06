using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;

public class CDOAOCBBPDC : FCLKCDJPPHF
{
	[CompilerGenerated]
	private sealed class PBEKHFBJBEL
	{
		public bool isPlayingAnimation;

		public PBEKHFBJBEL()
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

		internal void JJOLHEEHGNG()
		{
			isPlayingAnimation = false;
		}
	}

	[CompilerGenerated]
	private sealed class LCHHJJCDFDE
	{
		public bool waitCloseDialog;

		public LCHHJJCDFDE()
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

		internal void ADKHGMKAECJ()
		{
			waitCloseDialog = false;
		}
	}

	[CompilerGenerated]
	private sealed class PEOPBGLCIMH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CDOAOCBBPDC _003C_003E4__this;

		private PBEKHFBJBEL _003C_003E8__1;

		private LCHHJJCDFDE _003C_003E8__2;

		private NJJIFINPNME _003CmapNodeData_003E5__2;

		private BCBCGBMKDHJ _003CplayerGroupItem_003E5__3;

		private int _003Ci_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > (int)((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > (int)((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public PEOPBGLCIMH(int _003C_003E1__state)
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
			CDOAOCBBPDC cDOAOCBBPDC = _003C_003E4__this;
			NEGKOJICEIF DCNCKLOKFJM;
			int num3;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				cDOAOCBBPDC.DOOKDDOEPED.JFCJOJBLNGK(Singleton<EJNANJKMKOA>.Instance.GGNALMEANDN(), CDEEPBAMJLD: true);
				cDOAOCBBPDC.DOOKDDOEPED.CBCPFKFCCGJ(Singleton<EJNANJKMKOA>.Instance.BFMJGHDGEJI(), CDEEPBAMJLD: true);
				_003CmapNodeData_003E5__2 = Singleton<EJNANJKMKOA>.Instance.FKPBLJHONKL(cDOAOCBBPDC.OMHKNCEOJCI.MAPBNAFHLBB);
				if (_003CmapNodeData_003E5__2 == null || _003CmapNodeData_003E5__2.DBDHBLGKOII == null)
				{
					LoggerHelper.Error("[GuildWar]地图节点不存在或节点上没有玩家队伍，不能执行地图采集操作");
					return false;
				}
				_003CplayerGroupItem_003E5__3 = cDOAOCBBPDC.DOOKDDOEPED.MGGFPGCCHNP(_003CmapNodeData_003E5__2.DBDHBLGKOII.EEKPIJAHOFK);
				if (_003CplayerGroupItem_003E5__3 == null)
				{
					return false;
				}
				uint num2 = 0u;
				for (int i = 0; i < cDOAOCBBPDC.OMHKNCEOJCI.KLAFBIODJCO.Count; i++)
				{
					IJHEDAONNFJ iJHEDAONNFJ = cDOAOCBBPDC.OMHKNCEOJCI.KLAFBIODJCO.get_Item(i);
					if (iJHEDAONNFJ.EBIKBKEKOHI != 0)
					{
						num2 = 0u;
						break;
					}
					if (iJHEDAONNFJ.DFDGINAKJLM != 0)
					{
						FEJHIIBMOMM dataById = LKPKEOCIFAI.MJKMPFOLMJK.GetDataById(iJHEDAONNFJ.DFDGINAKJLM);
						if (dataById.MFMILBNKCPM > num2)
						{
							num2 = dataById.MFMILBNKCPM;
						}
					}
				}
				if (num2 != 0)
				{
					_003C_003E8__1 = new PBEKHFBJBEL();
					_003C_003E8__1.isPlayingAnimation = true;
					switch ((CDHFACOHCLM)LKPKEOCIFAI.JHLCGPCAAIH.GetDataById(_003CmapNodeData_003E5__2.PPJLBADPBMB).DHFDLIIJLKP)
					{
					case CDHFACOHCLM.Collect:
						cDOAOCBBPDC.DOOKDDOEPED.FCGEFLHFKGN(_003CplayerGroupItem_003E5__3.LAAEEFGDILH, num2, () =>
						{
							_003C_003E8__1.isPlayingAnimation = false;
						});
						break;
					case CDHFACOHCLM.Exploration:
						cDOAOCBBPDC.DOOKDDOEPED.JHILCBDHIOP(_003CplayerGroupItem_003E5__3.LAAEEFGDILH, num2, () =>
						{
							_003C_003E8__1.isPlayingAnimation = false;
						});
						break;
					case CDHFACOHCLM.Mapping:
						cDOAOCBBPDC.DOOKDDOEPED.HKJFKIMDFAN(_003CplayerGroupItem_003E5__3.LAAEEFGDILH, num2, () =>
						{
							_003C_003E8__1.isPlayingAnimation = false;
						});
						break;
					}
					goto IL_021b;
				}
				goto IL_022f;
			}
			case 1:
				_003C_003E1__state = -1;
				goto IL_021b;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_0333;
				}
				IL_021b:
				if (_003C_003E8__1.isPlayingAnimation)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003E8__1 = null;
				goto IL_022f;
				IL_0359:
				if (_003Ci_003E5__4 < cDOAOCBBPDC.OMHKNCEOJCI.KLAFBIODJCO.Count)
				{
					IJHEDAONNFJ iJHEDAONNFJ2 = cDOAOCBBPDC.OMHKNCEOJCI.KLAFBIODJCO.get_Item(_003Ci_003E5__4);
					if (iJHEDAONNFJ2.DFDGINAKJLM != 0 && LKPKEOCIFAI.MJKMPFOLMJK.GetDataById(iJHEDAONNFJ2.DFDGINAKJLM).MFMILBNKCPM > 4)
					{
						_003C_003E8__2 = new LCHHJJCDFDE();
						_003C_003E8__2.waitCloseDialog = true;
						CFLDFBFEKPP.NJCIFIOEKHK lCHDHKPOFMB = new CFLDFBFEKPP.NJCIFIOEKHK
						{
							OEFOFOENJAE = iJHEDAONNFJ2.DFDGINAKJLM,
							LBICNHFEIDA = () =>
							{
								_003C_003E8__2.waitCloseDialog = false;
							}
						};
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarSpecialItemDetailsDialog, lCHDHKPOFMB);
						goto IL_0333;
					}
					goto IL_0347;
				}
				return false;
				IL_0333:
				if (_003C_003E8__2.waitCloseDialog)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				_003C_003E8__2 = null;
				goto IL_0347;
				IL_022f:
				cDOAOCBBPDC.DOOKDDOEPED.ALPIKGFBEFN(_003CplayerGroupItem_003E5__3.LAAEEFGDILH);
				if (!cDOAOCBBPDC.DOOKDDOEPED.CFDOAINLGKB<NEGKOJICEIF>(out DCNCKLOKFJM))
				{
					cDOAOCBBPDC.DOOKDDOEPED.OENCANLENMN(_003CmapNodeData_003E5__2);
				}
				else
				{
					DCNCKLOKFJM.HMJKIFFNIFE(_003CmapNodeData_003E5__2);
				}
				_003Ci_003E5__4 = 0;
				goto IL_0359;
				IL_0347:
				num3 = _003Ci_003E5__4 + 1;
				_003Ci_003E5__4 = num3;
				goto IL_0359;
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

	private NHOCDLPLBOI OMHKNCEOJCI;

	private IEnumerator CALAGKJPPDG;

	[IteratorStateMachine(typeof(PEOPBGLCIMH))]
	private IEnumerator FFNMEJFGEAJ()
	{
		//yield-return decompiler failed: Could not find currentField
		return new PEOPBGLCIMH(0)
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
		OMHKNCEOJCI = DMLAAAJAFLL as NHOCDLPLBOI;
	}

	public override void Update(float PHLIBECGKMO)
	{
		if (!CALAGKJPPDG.MoveNext())
		{
			HHJFKIFEALP();
		}
	}

	public override void MHEEICBDOEE()
	{
	}
}
