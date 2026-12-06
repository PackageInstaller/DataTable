using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Data;
using GF2.Message;
using LogEngine;
using UI.UIGizmos.uHyperTextExtensions;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KEDDNGKIAEA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private enum FEOOMPCBKJL
	{
		None,
		Equip,
		Unload,
		Replace
	}

	[CompilerGenerated]
	private sealed class HLONONFCLOC
	{
		public LMECEJCMHGC slotItem;

		public KEDDNGKIAEA _003C_003E4__this;

		internal void FFFLFHNKIMK(GameObject o)
		{
			bool flag = slotItem.AIBILHGIDKH != _003C_003E4__this.HMBMDLAOOCK?.AIBILHGIDKH;
			_003C_003E4__this.BHJDPPFLDPM(slotItem, flag, ENDKBHEGJFI: true, flag);
		}

		public HLONONFCLOC()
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
	private sealed class EDFCDHECDFP
	{
		public LMECEJCMHGC slotItem;

		public KEDDNGKIAEA _003C_003E4__this;

		public EDFCDHECDFP()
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

		internal void OJKIIGAIJIE(GameObject o)
		{
			bool flag = slotItem.AIBILHGIDKH != _003C_003E4__this.HMBMDLAOOCK?.AIBILHGIDKH;
			_003C_003E4__this.BHJDPPFLDPM(slotItem, flag, ENDKBHEGJFI: true, flag);
		}
	}

	[CompilerGenerated]
	private sealed class EJHLPOLLOHK
	{
		public LMECEJCMHGC slotItem;

		public KEDDNGKIAEA _003C_003E4__this;

		public EJHLPOLLOHK()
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

		internal void DNDBHKGHDIJ(GameObject o)
		{
			bool flag = slotItem.AIBILHGIDKH != _003C_003E4__this.HMBMDLAOOCK?.AIBILHGIDKH;
			_003C_003E4__this.BHJDPPFLDPM(slotItem, flag, ENDKBHEGJFI: true, flag);
		}
	}

	[CompilerGenerated]
	private sealed class KOIEHEIKPNG
	{
		public LMECEJCMHGC slotItem;

		public KEDDNGKIAEA _003C_003E4__this;

		internal void PEHCLDAJCEO(GameObject o)
		{
			bool flag = slotItem.AIBILHGIDKH != _003C_003E4__this.HMBMDLAOOCK?.AIBILHGIDKH;
			_003C_003E4__this.BHJDPPFLDPM(slotItem, flag, ENDKBHEGJFI: true, flag);
		}

		public KOIEHEIKPNG()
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
	private sealed class MHCKPODMDEL
	{
		public KEDDNGKIAEA _003C_003E4__this;

		public PBABGDFGAPJ data;

		public Action _003C_003E9__4;

		internal void MFBKCHJEJKG()
		{
			_003C_003E4__this.GKNNIMNMJOG = false;
			_003C_003E4__this.KBHFGLFJEID(data, OOCMAFMMDKF: false);
		}

		internal void DHNNOBEBOKH()
		{
			if (_003C_003E4__this.HMBMDLAOOCK.NBNIHALBNDM.GBPEAPADEMG.KJIHEGPIOPH == 4)
			{
				ulong hMGLJLNFOOC = _003C_003E4__this.HMBMDLAOOCK.NBNIHALBNDM.HMGLJLNFOOC;
				uint cBJNDIILHBB = 0u;
				uint num = 0u;
				foreach (ulong item in Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(_003C_003E4__this.FPFOLIDNJCA).DHANAGEHHOM.MICIAEFKDCO)
				{
					if (item == hMGLJLNFOOC)
					{
						cBJNDIILHBB = num;
						break;
					}
					num++;
				}
				_003C_003E4__this.GKNNIMNMJOG = true;
				_003C_003E4__this.IAFBCFMKDBO(AODAJENKGLL.Public, cBJNDIILHBB, 0u, 0u, () =>
				{
					_003C_003E4__this.GKNNIMNMJOG = false;
					_003C_003E4__this.KBHFGLFJEID(data, OOCMAFMMDKF: false);
				});
			}
			else
			{
				_003C_003E4__this.KBHFGLFJEID(data, OOCMAFMMDKF: false);
			}
		}

		public MHCKPODMDEL()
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
	private sealed class LEGFIEFAFEH
	{
		public KEDDNGKIAEA _003C_003E4__this;

		public HJLJHLLOCCF item;

		public LEGFIEFAFEH()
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

		internal void GLBNAFDOMDL(GameObject go)
		{
			_003C_003E4__this.KPGHNELCAIH(item);
		}
	}

	[CompilerGenerated]
	private sealed class FDOLGEOBEGE
	{
		public KEDDNGKIAEA _003C_003E4__this;

		public FEOOMPCBKJL assemblyType;

		internal void CFHEHOFLKDC(GameObject go)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF5*/;
		}

		internal void PEKJIJPNCEG(GameObject go)
		{
			if (_003C_003E4__this.BMGGKDHEGML == null)
			{
				_003C_003E4__this.DHKANLEIBBF(_003C_003E4__this.HMBMDLAOOCK?.NBNIHALBNDM, assemblyType);
			}
			else
			{
				_003C_003E4__this.DHKANLEIBBF(_003C_003E4__this.JAHCPALGBHD, assemblyType);
			}
		}

		public FDOLGEOBEGE()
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

		internal void BLHMDCPIGKF(GameObject go)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF5*/;
		}
	}

	[CompilerGenerated]
	private sealed class FDPJIMNFLAH
	{
		public PBABGDFGAPJ pluginData;

		public KEDDNGKIAEA _003C_003E4__this;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void BHIHNNLEDGN(bool isOn)
		{
			if (isOn == Singleton<IPOOJMGOLIE>.Instance.OCPCPAPOHFG(pluginData.HMGLJLNFOOC))
			{
				return;
			}
			Singleton<IPOOJMGOLIE>.Instance.GNNEJAMMAMN(pluginData.HMGLJLNFOOC, isOn, (int code) =>
			{
				if (code == -1000001)
				{
					_003C_003E4__this.JJJFDMEIEAG(pluginData);
					_003C_003E4__this.OFJNCCMHBCJ(_003C_003E4__this.HMBMDLAOOCK, FKAKNGIELCK: true, ENDKBHEGJFI: false);
				}
			});
		}

		public FDPJIMNFLAH()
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

		internal void OFFGPFHPAOK(int code)
		{
			if (code == -1000001)
			{
				_003C_003E4__this.JJJFDMEIEAG(pluginData);
				_003C_003E4__this.OFJNCCMHBCJ(_003C_003E4__this.HMBMDLAOOCK, FKAKNGIELCK: true, ENDKBHEGJFI: false);
			}
		}
	}

	[CompilerGenerated]
	private sealed class MDLAPGPCJCA
	{
		public Action callback;

		internal void GEFBGKCEIBH(int rtCode)
		{
			if (rtCode.PDGJBGCPCDD())
			{
				callback?.Invoke();
			}
		}

		public MDLAPGPCJCA()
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
	private sealed class CGPFNKDJNAH
	{
		public Action callback;

		public CGPFNKDJNAH()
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

		internal void IAHHGPNFCDB(int rtCode)
		{
			if (rtCode.PDGJBGCPCDD())
			{
				callback?.Invoke();
			}
		}
	}

	[CompilerGenerated]
	private sealed class KFGOPJBADOG
	{
		public bool needUnload;

		public bool isTalentMovingSlot;

		public KEDDNGKIAEA _003C_003E4__this;

		public int sameTalentSlotId;

		public PBABGDFGAPJ data;

		public Action _003C_003E9__1;

		public Action _003C_003E9__6;

		public MessageBoxAction _003C_003E9__2;

		public MessageBoxAction _003C_003E9__3;

		internal void CPIFIHIAJLK()
		{
			_003C_003E4__this.MJLCLMHLCJE(AODAJENKGLL.Public, (uint)_003C_003E4__this.HMBMDLAOOCK.CBJNDIILHBB, data.HMGLJLNFOOC, () =>
			{
				//IL_000c: Invalid comparison between Unknown and I4
				if (checked((nuint)/*Error: ldloca 27 (out-of-bounds)*/) != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000d: Stack underflow*/ >= (int)((sbyte[])/*Error near IL_000c: Stack underflow*/)[2])
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000f: Read out of bounds.*/;
			});
		}

		public KFGOPJBADOG()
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

		internal void KNPIPDGBCDL()
		{
			_003C_003E4__this.MJLCLMHLCJE(AODAJENKGLL.Public, (uint)_003C_003E4__this.HMBMDLAOOCK.CBJNDIILHBB, data.HMGLJLNFOOC, () =>
			{
				//IL_000c: Invalid comparison between Unknown and I4
				if (checked((nuint)/*Error: ldloca 27 (out-of-bounds)*/) != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000d: Stack underflow*/ >= (int)((sbyte[])/*Error near IL_000c: Stack underflow*/)[2])
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000f: Read out of bounds.*/;
			});
		}

		internal void OKLHOEHLNEN(object obj)
		{
			_003C_003E4__this.CHEADINBPPA = true;
		}

		internal void GFAMNGBIFAK()
		{
			if (needUnload)
			{
				if (isTalentMovingSlot)
				{
					_003C_003E4__this.IAFBCFMKDBO(AODAJENKGLL.Public, (uint)sameTalentSlotId, 0u, 0u, () =>
					{
						_003C_003E4__this.MJLCLMHLCJE(AODAJENKGLL.Public, (uint)_003C_003E4__this.HMBMDLAOOCK.CBJNDIILHBB, data.HMGLJLNFOOC, () =>
						{
							//IL_000c: Invalid comparison between Unknown and I4
							if (checked((nuint)/*Error: ldloca 27 (out-of-bounds)*/) != 0)
							{
								/*Error: Invalid branch target*/;
							}
							if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							if ((int)/*Error near IL_000d: Stack underflow*/ >= (int)((sbyte[])/*Error near IL_000c: Stack underflow*/)[2])
							{
								/*Error: Invalid branch target*/;
							}
							if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_000f: Read out of bounds.*/;
						});
					});
					return;
				}
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(197009), null, (object o) =>
				{
					_003C_003E4__this.IAFBCFMKDBO(AODAJENKGLL.Public, (uint)sameTalentSlotId, 0u, 0u, () =>
					{
						_003C_003E4__this.MJLCLMHLCJE(AODAJENKGLL.Public, (uint)_003C_003E4__this.HMBMDLAOOCK.CBJNDIILHBB, data.HMGLJLNFOOC, () =>
						{
							//IL_000c: Invalid comparison between Unknown and I4
							if (checked((nuint)/*Error: ldloca 27 (out-of-bounds)*/) != 0)
							{
								/*Error: Invalid branch target*/;
							}
							if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							if ((int)/*Error near IL_000d: Stack underflow*/ >= (int)((sbyte[])/*Error near IL_000c: Stack underflow*/)[2])
							{
								/*Error: Invalid branch target*/;
							}
							if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_000f: Read out of bounds.*/;
						});
					});
				}, (object obj) =>
				{
					_003C_003E4__this.CHEADINBPPA = true;
				});
				return;
			}
			_003C_003E4__this.MJLCLMHLCJE(AODAJENKGLL.Public, (uint)_003C_003E4__this.HMBMDLAOOCK.CBJNDIILHBB, data.HMGLJLNFOOC, () =>
			{
				//IL_000c: Invalid comparison between Unknown and I4
				if (checked((nuint)/*Error: ldloca 27 (out-of-bounds)*/) != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000d: Stack underflow*/ >= (int)((sbyte[])/*Error near IL_000c: Stack underflow*/)[2])
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000f: Read out of bounds.*/;
			});
		}

		internal void EKGNACIAABO(object o)
		{
			_003C_003E4__this.IAFBCFMKDBO(AODAJENKGLL.Public, (uint)sameTalentSlotId, 0u, 0u, () =>
			{
				_003C_003E4__this.MJLCLMHLCJE(AODAJENKGLL.Public, (uint)_003C_003E4__this.HMBMDLAOOCK.CBJNDIILHBB, data.HMGLJLNFOOC, () =>
				{
					//IL_000c: Invalid comparison between Unknown and I4
					if (checked((nuint)/*Error: ldloca 27 (out-of-bounds)*/) != 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_000d: Stack underflow*/ >= (int)((sbyte[])/*Error near IL_000c: Stack underflow*/)[2])
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_000f: Read out of bounds.*/;
				});
			});
		}
	}

	[CompilerGenerated]
	private sealed class DKEGGHPKBJB
	{
		public bool found;

		public KEDDNGKIAEA _003C_003E4__this;

		public uint loveTalentSlotId;

		public PBABGDFGAPJ data;

		public Action _003C_003E9__1;

		public DKEGGHPKBJB()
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

		internal void AHOGBGHGFOE()
		{
			if (found)
			{
				_003C_003E4__this.IAFBCFMKDBO(AODAJENKGLL.Public, loveTalentSlotId, data.EINHMLNLKGM, 0u, () =>
				{
					_003C_003E4__this.MJLCLMHLCJE(AODAJENKGLL.Love, (uint)_003C_003E4__this.HMBMDLAOOCK.CBJNDIILHBB, data.HMGLJLNFOOC, () =>
					{
						PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(180014));
					});
				});
			}
			else
			{
				_003C_003E4__this.MJLCLMHLCJE(AODAJENKGLL.Love, (uint)_003C_003E4__this.HMBMDLAOOCK.CBJNDIILHBB, data.HMGLJLNFOOC, () =>
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(180014));
				});
			}
		}

		internal void EGEMNOJKMIA()
		{
			_003C_003E4__this.MJLCLMHLCJE(AODAJENKGLL.Love, (uint)_003C_003E4__this.HMBMDLAOOCK.CBJNDIILHBB, data.HMGLJLNFOOC, () =>
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(180014));
			});
		}
	}

	[CompilerGenerated]
	private sealed class ODCBFNIHDAJ
	{
		public Action equipAction;

		public KEDDNGKIAEA _003C_003E4__this;

		internal void MCHJEPKGBAK(object o)
		{
			equipAction?.Invoke();
		}

		internal void OAOILPNFAAA(object o)
		{
			_003C_003E4__this.CHEADINBPPA = true;
		}

		public ODCBFNIHDAJ()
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

	private bool AOBCONKLOCP;

	private bool OABOBCLPHDI;

	private uint FPFOLIDNJCA;

	private bool MOBMFPEBLLF;

	private bool GKNNIMNMJOG;

	private Tweener EMGHKJGHGNK;

	private LMECEJCMHGC HMBMDLAOOCK;

	private PBABGDFGAPJ MNIBCAFFNNI;

	private HJLJHLLOCCF BMGGKDHEGML;

	private List<HJLJHLLOCCF> EDBKFLLFFCD = new List<HJLJHLLOCCF>();

	private PBABGDFGAPJ JAHCPALGBHD;

	private ulong FDGECOLAGLO;

	private List<PBABGDFGAPJ> JPNMILBAILH = new List<PBABGDFGAPJ>();

	private List<LMECEJCMHGC> LDOCHNPEMLN = new List<LMECEJCMHGC>();

	private List<LMECEJCMHGC> OHPICNPKFKP = new List<LMECEJCMHGC>();

	private List<LMECEJCMHGC> NMPKJMKEANL = new List<LMECEJCMHGC>();

	private List<LMECEJCMHGC> POAFKPHHJCE = new List<LMECEJCMHGC>();

	private List<NJHEFILLPKA> GPHCAEMIOJJ = new List<NJHEFILLPKA>();

	private List<PGBHFBFOJID> PPLOKJCGEDL = new List<PGBHFBFOJID>();

	private List<BNJNAAKCNJE> EBMMJDCGDKA = new List<BNJNAAKCNJE>();

	private OCMLLMPANHL JNGPLDNNDKN;

	private NPKBCGIDHLG BHOEBGGMMPJ;

	private OKMDJIKCJDH HPGGDJDIBMF;

	private FJGJIFGGIGD HOLPOMKHNGE;

	private bool ALLDLGDDAPO;

	private bool FKNJOCFOFIK;

	private bool CHEADINBPPA;

	private bool LKFGLPFKHPO;

	private bool EJHFIAOBMIL;

	private ComScreenItemV2Talent KOCCAFPIGEO;

	private NKGGOFPEMDB ELNGCLPBOGN;

	private UICommonContainer PGEOFONFHEF;

	private GIEGNPNOLHM GJBCPBGGIMI;

	private GIEGNPNOLHM LMBGJOCKGBF;

	private HIGPONMAJIA HIJEJFLAHFO;

	private HIGPONMAJIA GBPEFMJDKHG;

	private uint AJNFFKNONGP;

	private const uint NBJAINKEFAJ = 1u;

	private bool BFFLFHOOIEF;

	private EOICOPLMKAL EPKCNLCKBAA;

	private PCNIPMMOGML NKHKCGIMGKM;

	private List<PBABGDFGAPJ> GFMDHNOGLNH = new List<PBABGDFGAPJ>();

	private List<PBABGDFGAPJ> MHBLFDOGIEF = new List<PBABGDFGAPJ>();

	private List<PBABGDFGAPJ> HDJGJEHBCOB = new List<PBABGDFGAPJ>();

	private List<PBABGDFGAPJ> PJOILBIOHLA = new List<PBABGDFGAPJ>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button KNLDCCFGPJA;

	private Button EDLAFMDLDCB;

	private Button EHHCDDFNJNL;

	private Button JAPJDGFGFPN;

	private Button KMCPEAMJALF;

	private VirtualListEx FHDKEHCNBEM;

	private Animator EOBHELMIIEL;

	private RectTransform GNFHEGJOLAO;

	private RectTransform PJMFIBGJDIJ;

	private RectTransform NLDHAJNIPEN;

	private RectTransform HFGHFMJGDEH;

	private RectTransform PLANLEMDGMC;

	private RectTransform GFEGGCGACEL;

	private RectTransform MKHIDAGGAKH;

	private Text PAHGIFJBDIM;

	private Text LHNEGEECNLH;

	private Image MFKJAPBBBAB;

	private UIRichText MJFBGAPPMIF;

	private TextFit IJDNAALKBEE;

	private Text GMONLKAFCIJ;

	private RectTransform OHKMBHIGNEL;

	private Animator LJIDLHJHKPH;

	private Text EKKPOFPCBAH;

	private RectTransform CJFGBEHPGAK;

	private Button HKOJPDINBFE;

	private ScrollListChild JKGDHKAEBEM;

	private RectTransform PFBABGBJCEC;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform KIEAENCEMAE;

	private RectTransform DIFDOJCCIPN;

	private RectTransform AKINEKMDNKM;

	private RectTransform FALPOOIHGPA;

	private RectTransform JGIFNDFNILA;

	private ScrollListChild PCIDMFNEHIK;

	private RectTransform BGFJHLFOEBB;

	private RectTransform EAMAENAGFLD;

	private ScrollListChild LHLAAEDHKGI;

	private RectTransform JNBGEOGAOAE;

	private ScrollListChild PJAJKNBKOGJ;

	private Button IFENNPCHPLH;

	private ScrollListChild NFEDMCDKLOO;

	private RectTransform OLEPEEFLBDH;

	private RectTransform BFOOKOHMLPL;

	private RectTransform BOOENLEHLLO;

	private RectTransform IPOLCFJDAMF;

	private ScrollListChild HDONMDBEDGE;

	private Text HOCBFALEKIO;

	private Image GBPKIOJKBPO;

	private TextImgColorList KNKJNMJOFAB;

	private Button MHEFLNCCLNO;

	private RectTransform MBCGLMPIELG;

	private RectTransform KAONAEFAAJP;

	private Button IJDMJKMIAKL;

	private Button PPBBCLODNPM;

	private RectTransform GOCNKEIBCMD;

	private RectTransform EJHOOJKGKLF;

	private GFPSNavigableGrid HGPMGAEKBMA;

	private RectTransform EPMPLCGKANF;

	private RectTransform CJEOKHAFCNO;

	private RectTransform KOFEJMABFOE;

	private RectTransform BCPCDINJNFA;

	private HIDInputBindPage MBNHFGHIPCJ;

	private LuaBindingNew BCMPKEJBCBB;

	private HIDInputBindMainPage AIMGDMHHJLH;

	private RectTransform MKLADDAAOHL;

	private RectTransform GLLLDDPPDHI;

	private GFPSNavigableGrid HCONJEKJMEA;

	private Button MMLPLNAPLKN;

	private RectTransform DEEJGLCOMNK;

	private RectTransform ECEHPDFLCOG;

	private Text BFKJGDFBDJA;

	private RectTransform JHINHCEGENH;

	private void KBHFGLFJEID(PBABGDFGAPJ DMLAAAJAFLL, bool OOCMAFMMDKF = true)
	{
		KFGOPJBADOG CS_0024_003C_003E8__locals30 = new KFGOPJBADOG();
		CS_0024_003C_003E8__locals30._003C_003E4__this = this;
		CS_0024_003C_003E8__locals30.data = DMLAAAJAFLL;
		CS_0024_003C_003E8__locals30.sameTalentSlotId = -1;
		CS_0024_003C_003E8__locals30.isTalentMovingSlot = false;
		if (IPOOJMGOLIE.BKIILNNLLPD(CS_0024_003C_003E8__locals30.data.KOKKEMABOMA))
		{
			for (int i = 0; i < OHPICNPKFKP.Count; i++)
			{
				PBABGDFGAPJ pBABGDFGAPJ = OHPICNPKFKP.get_Item(i)?.NBNIHALBNDM;
				if (pBABGDFGAPJ != null)
				{
					if (pBABGDFGAPJ.HMGLJLNFOOC == CS_0024_003C_003E8__locals30.data.HMGLJLNFOOC && i != HMBMDLAOOCK.CBJNDIILHBB)
					{
						CS_0024_003C_003E8__locals30.sameTalentSlotId = i;
						CS_0024_003C_003E8__locals30.isTalentMovingSlot = true;
						break;
					}
					if (pBABGDFGAPJ.KOKKEMABOMA == CS_0024_003C_003E8__locals30.data.KOKKEMABOMA)
					{
						CS_0024_003C_003E8__locals30.sameTalentSlotId = i;
						break;
					}
				}
			}
		}
		CS_0024_003C_003E8__locals30.needUnload = CS_0024_003C_003E8__locals30.sameTalentSlotId >= 0 && CS_0024_003C_003E8__locals30.sameTalentSlotId != HMBMDLAOOCK.CBJNDIILHBB;
		BOPDJOBFFFE(CS_0024_003C_003E8__locals30.data, () =>
		{
			if (CS_0024_003C_003E8__locals30.needUnload)
			{
				if (CS_0024_003C_003E8__locals30.isTalentMovingSlot)
				{
					CS_0024_003C_003E8__locals30._003C_003E4__this.IAFBCFMKDBO(AODAJENKGLL.Public, (uint)CS_0024_003C_003E8__locals30.sameTalentSlotId, 0u, 0u, () =>
					{
						CS_0024_003C_003E8__locals30._003C_003E4__this.MJLCLMHLCJE(AODAJENKGLL.Public, (uint)CS_0024_003C_003E8__locals30._003C_003E4__this.HMBMDLAOOCK.CBJNDIILHBB, CS_0024_003C_003E8__locals30.data.HMGLJLNFOOC, () =>
						{
							//IL_000c: Invalid comparison between Unknown and I4
							if (checked((nuint)/*Error: ldloca 27 (out-of-bounds)*/) != 0)
							{
								/*Error: Invalid branch target*/;
							}
							if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							if ((int)/*Error near IL_000d: Stack underflow*/ >= (int)((sbyte[])/*Error near IL_000c: Stack underflow*/)[2])
							{
								/*Error: Invalid branch target*/;
							}
							if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_000f: Read out of bounds.*/;
						});
					});
				}
				else
				{
					MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(197009), null, (object o) =>
					{
						CS_0024_003C_003E8__locals30._003C_003E4__this.IAFBCFMKDBO(AODAJENKGLL.Public, (uint)CS_0024_003C_003E8__locals30.sameTalentSlotId, 0u, 0u, () =>
						{
							CS_0024_003C_003E8__locals30._003C_003E4__this.MJLCLMHLCJE(AODAJENKGLL.Public, (uint)CS_0024_003C_003E8__locals30._003C_003E4__this.HMBMDLAOOCK.CBJNDIILHBB, CS_0024_003C_003E8__locals30.data.HMGLJLNFOOC, () =>
							{
								//IL_000c: Invalid comparison between Unknown and I4
								if (checked((nuint)/*Error: ldloca 27 (out-of-bounds)*/) != 0)
								{
									/*Error: Invalid branch target*/;
								}
								if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
								{
									/*Error: Invalid branch target*/;
								}
								if ((int)/*Error near IL_000d: Stack underflow*/ >= (int)((sbyte[])/*Error near IL_000c: Stack underflow*/)[2])
								{
									/*Error: Invalid branch target*/;
								}
								if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
								{
									/*Error: Invalid branch target*/;
								}
								/*Error near IL_000f: Read out of bounds.*/;
							});
						});
					}, (object obj) =>
					{
						CS_0024_003C_003E8__locals30._003C_003E4__this.CHEADINBPPA = true;
					});
				}
			}
			else
			{
				CS_0024_003C_003E8__locals30._003C_003E4__this.MJLCLMHLCJE(AODAJENKGLL.Public, (uint)CS_0024_003C_003E8__locals30._003C_003E4__this.HMBMDLAOOCK.CBJNDIILHBB, CS_0024_003C_003E8__locals30.data.HMGLJLNFOOC, () =>
				{
					//IL_000c: Invalid comparison between Unknown and I4
					if (checked((nuint)/*Error: ldloca 27 (out-of-bounds)*/) != 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_000d: Stack underflow*/ >= (int)((sbyte[])/*Error near IL_000c: Stack underflow*/)[2])
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_000f: Read out of bounds.*/;
				});
			}
		}, OOCMAFMMDKF);
	}

	[CompilerGenerated]
	private void PDKCLGOCELB(GameObject BPHHALPPCME)
	{
		LFMIBBIFDFM();
	}

	private void BLBLMNGFKMF()
	{
		HNPDKPBBNJF.EJIOKCJNFOL(GLLLDDPPDHI, JLDANEKNAAH: true);
		HNPDKPBBNJF.EJIOKCJNFOL(GLLLDDPPDHI.GetComponent<GFPSHintContainer>()?.HFMJBAMEBMN, JLDANEKNAAH: true);
	}

	private void PGLGEEPGDHF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		for (int i = 0; i < EDBKFLLFFCD.Count; i++)
		{
			EDBKFLLFFCD.get_Item(i).CIHPBKCKGDC();
		}
	}

	private void OFJNCCMHBCJ(LMECEJCMHGC FEGHKMHMHPE, bool FKAKNGIELCK = false, bool ENDKBHEGJFI = true, bool DACHODIJMJJ = false)
	{
		if (!ALLDLGDDAPO)
		{
			IBMFAMPNNBJ();
		}
		MNIBCAFFNNI = ((FEGHKMHMHPE.NBNIHALBNDM.KOKKEMABOMA != 0) ? FEGHKMHMHPE.NBNIHALBNDM : null);
		JPNMILBAILH = new List<PBABGDFGAPJ>();
		List<PBABGDFGAPJ> list = new List<PBABGDFGAPJ>();
		if (FKAKNGIELCK)
		{
			GCFBMIEJGIM(FHHMKBHPDKP(FEGHKMHMHPE.AIBILHGIDKH));
		}
		if (DACHODIJMJJ)
		{
			KOCCAFPIGEO.GEJNFGFOPHG();
		}
		list = KOCCAFPIGEO.FNOOFEDENDP() as List<PBABGDFGAPJ>;
		HNPDKPBBNJF.EJIOKCJNFOL(NLDHAJNIPEN, list.Count == 0);
		FHDKEHCNBEM.NDHGHLJMJKB = 0;
		FHDKEHCNBEM.OOBMAFNFHCM();
		HNPDKPBBNJF.EJIOKCJNFOL(BGFJHLFOEBB, list.Count != 0);
		HNPDKPBBNJF.EJIOKCJNFOL(PLANLEMDGMC, JLDANEKNAAH: true);
		if (list.Count > 0)
		{
			for (int i = 0; i <= list.Count - 1; i++)
			{
				JPNMILBAILH.Add(list.get_Item(i));
			}
			HNPDKPBBNJF.EJIOKCJNFOL(OHKMBHIGNEL, JLDANEKNAAH: true);
			FKNJOCFOFIK = true;
			HNPDKPBBNJF.EJIOKCJNFOL(EKKPOFPCBAH, JLDANEKNAAH: false);
		}
		else
		{
			HNPDKPBBNJF.EJIOKCJNFOL(EKKPOFPCBAH, JLDANEKNAAH: false);
			if (FKNJOCFOFIK)
			{
				HNPDKPBBNJF.EJIOKCJNFOL(OHKMBHIGNEL, JLDANEKNAAH: false);
				FKNJOCFOFIK = false;
			}
			switch (FEGHKMHMHPE.AIBILHGIDKH)
			{
			case AODAJENKGLL.Private:
				GMONLKAFCIJ.text = HOMJKCMHFCE.OEFJKLGKDEC(180027);
				break;
			case AODAJENKGLL.Public:
				GMONLKAFCIJ.text = HOMJKCMHFCE.OEFJKLGKDEC(180028);
				break;
			case AODAJENKGLL.Love:
				GMONLKAFCIJ.text = HOMJKCMHFCE.OEFJKLGKDEC(592063);
				break;
			case AODAJENKGLL.Sp:
				GMONLKAFCIJ.text = HOMJKCMHFCE.OEFJKLGKDEC(393022);
				break;
			}
		}
		FHDKEHCNBEM.ABEOKLHACPO = IMEGMNLEKDE;
		FHDKEHCNBEM.PLPAJEHLGFB = IBKHNIKNMJB;
		FHDKEHCNBEM.NDHGHLJMJKB = 0;
		FHDKEHCNBEM.NDHGHLJMJKB = JPNMILBAILH.Count;
		FHDKEHCNBEM.OOBMAFNFHCM();
		FHDKEHCNBEM.BHLFAFJOPOJ(JPNMILBAILH.Count);
		if ((HMBMDLAOOCK.AIBILHGIDKH != AODAJENKGLL.Private) & ENDKBHEGJFI)
		{
			DEOOPADJNJA();
		}
		IJGPFBPGCGD();
		NIMJMKKMFDJ();
	}

	private void EAFDDPFKCIO(bool IKNBKDJPBMC)
	{
		HNPDKPBBNJF.EJIOKCJNFOL(KIEAENCEMAE, !IKNBKDJPBMC);
	}

	private void OOMINBJPFDA()
	{
		if (ALLDLGDDAPO)
		{
			OEGHDGIJMJK();
		}
		else
		{
			JDCDBANLCCB();
		}
	}

	private OONLPLPJHMF BFMNACHCIFA()
	{
		HJLJHLLOCCF hJLJHLLOCCF = new HJLJHLLOCCF(FAALMOIFKAC.transform, FAALMOIFKAC);
		return new OONLPLPJHMF
		{
			DNGMPHCIJAM = hJLJHLLOCCF.GKFHOGCPLLG.gameObject,
			DMLAAAJAFLL = hJLJHLLOCCF
		};
	}

	private void MEOMEKIEHAO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (ALLDLGDDAPO)
		{
			CKICNBEELJP();
			if (HMBMDLAOOCK != null)
			{
				JPNMILBAILH.Clear();
				EDBKFLLFFCD.Clear();
				OFJNCCMHBCJ(HMBMDLAOOCK, FKAKNGIELCK: true);
			}
			IBMFAMPNNBJ(KLIBKJKCJHE: false);
		}
		else
		{
			OEGHDGIJMJK(KLIBKJKCJHE: false);
		}
		IJGPFBPGCGD();
		List<PBABGDFGAPJ> list = Singleton<IPOOJMGOLIE>.Instance.FBGJHMAOIOL(FPFOLIDNJCA);
		List<PBABGDFGAPJ> list2 = Singleton<IPOOJMGOLIE>.Instance.LAKGLEMNPJH(FPFOLIDNJCA);
		List<PBABGDFGAPJ> list3 = Singleton<IPOOJMGOLIE>.Instance.CEJGGNLIELC(FPFOLIDNJCA);
		List<PBABGDFGAPJ> list4 = Singleton<IPOOJMGOLIE>.Instance.KMPCDHOCGAN(FPFOLIDNJCA);
		for (int i = 0; i <= list.Count - 1; i++)
		{
			PBABGDFGAPJ jGAMHBIMEAL = list.get_Item(i);
			LDOCHNPEMLN.get_Item(i).PKBKGFGNFBL(AODAJENKGLL.Private, jGAMHBIMEAL, FPFOLIDNJCA, i);
		}
		for (int j = 0; j <= list2.Count - 1; j++)
		{
			PBABGDFGAPJ jGAMHBIMEAL2 = list2.get_Item(j);
			OHPICNPKFKP.get_Item(j).PKBKGFGNFBL(AODAJENKGLL.Public, jGAMHBIMEAL2, FPFOLIDNJCA, j);
		}
		if (list3.Count > 0)
		{
			PBABGDFGAPJ jGAMHBIMEAL3 = list3.get_Item(0);
			POAFKPHHJCE.get_Item(0).PKBKGFGNFBL(AODAJENKGLL.Love, jGAMHBIMEAL3, FPFOLIDNJCA, 0);
		}
		if (list4.Count > 0 && NMPKJMKEANL.Count > 0)
		{
			for (int k = 0; k <= list4.Count - 1; k++)
			{
				PBABGDFGAPJ jGAMHBIMEAL4 = list4.get_Item(k);
				NMPKJMKEANL.get_Item(k).PKBKGFGNFBL(AODAJENKGLL.Sp, jGAMHBIMEAL4, FPFOLIDNJCA, k);
			}
		}
		KPGHNELCAIH(null);
		EAHJALNEPMC();
		if (HMBMDLAOOCK != null)
		{
			BHJDPPFLDPM(HMBMDLAOOCK, FKAKNGIELCK: false, ENDKBHEGJFI: false);
		}
		OJGNHMKAIFD();
	}

	private void DHKANLEIBBF(PBABGDFGAPJ DMLAAAJAFLL, FEOOMPCBKJL GKBCBHPGJDI)
	{
		MHCKPODMDEL CS_0024_003C_003E8__locals21 = new MHCKPODMDEL();
		CS_0024_003C_003E8__locals21._003C_003E4__this = this;
		CS_0024_003C_003E8__locals21.data = DMLAAAJAFLL;
		GKNNIMNMJOG = false;
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num - AJNFFKNONGP < 1)
		{
			return;
		}
		AJNFFKNONGP = num;
		if (!CHEADINBPPA)
		{
			return;
		}
		switch (GKBCBHPGJDI)
		{
		case FEOOMPCBKJL.Equip:
			if (HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Private || HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Sp)
			{
				MJLCLMHLCJE(HMBMDLAOOCK.AIBILHGIDKH, (uint)HMBMDLAOOCK.CBJNDIILHBB, CS_0024_003C_003E8__locals21.data.KOKKEMABOMA, () =>
				{
					//IL_000c: Invalid comparison between Unknown and I4
					if (checked((nuint)/*Error: ldloca 27 (out-of-bounds)*/) != 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_000d: Stack underflow*/ >= (int)((sbyte[])/*Error near IL_000c: Stack underflow*/)[2])
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_000f: Read out of bounds.*/;
				});
			}
			else if (HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Love)
			{
				HFIHLEHPNCG(CS_0024_003C_003E8__locals21.data);
			}
			else if (HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Public)
			{
				KBHFGLFJEID(CS_0024_003C_003E8__locals21.data);
			}
			break;
		case FEOOMPCBKJL.Unload:
			IAFBCFMKDBO(HMBMDLAOOCK.AIBILHGIDKH, (uint)HMBMDLAOOCK.CBJNDIILHBB, 0u, CS_0024_003C_003E8__locals21.data.KOKKEMABOMA, () =>
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(180013));
			});
			break;
		case FEOOMPCBKJL.Replace:
			if (HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Private || HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Sp)
			{
				if (CS_0024_003C_003E8__locals21.data.EINHMLNLKGM == 0 || CS_0024_003C_003E8__locals21.data.EINHMLNLKGM == FPFOLIDNJCA)
				{
					MJLCLMHLCJE(HMBMDLAOOCK.AIBILHGIDKH, (uint)HMBMDLAOOCK.CBJNDIILHBB, CS_0024_003C_003E8__locals21.data.KOKKEMABOMA, () =>
					{
						PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(180014));
					});
				}
				else
				{
					LoggerHelper.Error("专属技能插件不可能属于其他人形！");
				}
			}
			else if (HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Love)
			{
				HFIHLEHPNCG(CS_0024_003C_003E8__locals21.data);
			}
			else
			{
				if (HMBMDLAOOCK.AIBILHGIDKH != AODAJENKGLL.Public)
				{
					break;
				}
				BOPDJOBFFFE(CS_0024_003C_003E8__locals21.data, () =>
				{
					if (CS_0024_003C_003E8__locals21._003C_003E4__this.HMBMDLAOOCK.NBNIHALBNDM.GBPEAPADEMG.KJIHEGPIOPH == 4)
					{
						ulong hMGLJLNFOOC = CS_0024_003C_003E8__locals21._003C_003E4__this.HMBMDLAOOCK.NBNIHALBNDM.HMGLJLNFOOC;
						uint cBJNDIILHBB = 0u;
						uint num2 = 0u;
						foreach (ulong item in Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(CS_0024_003C_003E8__locals21._003C_003E4__this.FPFOLIDNJCA).DHANAGEHHOM.MICIAEFKDCO)
						{
							if (item == hMGLJLNFOOC)
							{
								cBJNDIILHBB = num2;
								break;
							}
							num2++;
						}
						CS_0024_003C_003E8__locals21._003C_003E4__this.GKNNIMNMJOG = true;
						CS_0024_003C_003E8__locals21._003C_003E4__this.IAFBCFMKDBO(AODAJENKGLL.Public, cBJNDIILHBB, 0u, 0u, () =>
						{
							CS_0024_003C_003E8__locals21._003C_003E4__this.GKNNIMNMJOG = false;
							CS_0024_003C_003E8__locals21._003C_003E4__this.KBHFGLFJEID(CS_0024_003C_003E8__locals21.data, OOCMAFMMDKF: false);
						});
					}
					else
					{
						CS_0024_003C_003E8__locals21._003C_003E4__this.KBHFGLFJEID(CS_0024_003C_003E8__locals21.data, OOCMAFMMDKF: false);
					}
				});
			}
			break;
		}
		CHEADINBPPA = false;
	}

	private void IDKBFFLKBBH(FEOOMPCBKJL GKBCBHPGJDI)
	{
		FDOLGEOBEGE CS_0024_003C_003E8__locals15 = new FDOLGEOBEGE();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.assemblyType = GKBCBHPGJDI;
		HNPDKPBBNJF.EJIOKCJNFOL(EHHCDDFNJNL, CS_0024_003C_003E8__locals15.assemblyType == FEOOMPCBKJL.Equip);
		HNPDKPBBNJF.EJIOKCJNFOL(JAPJDGFGFPN, CS_0024_003C_003E8__locals15.assemblyType == FEOOMPCBKJL.Unload);
		HNPDKPBBNJF.EJIOKCJNFOL(KMCPEAMJALF, CS_0024_003C_003E8__locals15.assemblyType == FEOOMPCBKJL.Replace);
		if (CS_0024_003C_003E8__locals15.assemblyType == FEOOMPCBKJL.Equip)
		{
			MHCKECCEIAH.OONELAGKPLO(EHHCDDFNJNL.gameObject, 1u).onClick = (GameObject go) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF5*/;
			};
		}
		else if (CS_0024_003C_003E8__locals15.assemblyType == FEOOMPCBKJL.Unload)
		{
			MHCKECCEIAH.OONELAGKPLO(JAPJDGFGFPN.gameObject, 1u).onClick = (GameObject go) =>
			{
				if (CS_0024_003C_003E8__locals15._003C_003E4__this.BMGGKDHEGML == null)
				{
					CS_0024_003C_003E8__locals15._003C_003E4__this.DHKANLEIBBF(CS_0024_003C_003E8__locals15._003C_003E4__this.HMBMDLAOOCK?.NBNIHALBNDM, CS_0024_003C_003E8__locals15.assemblyType);
				}
				else
				{
					CS_0024_003C_003E8__locals15._003C_003E4__this.DHKANLEIBBF(CS_0024_003C_003E8__locals15._003C_003E4__this.JAHCPALGBHD, CS_0024_003C_003E8__locals15.assemblyType);
				}
			};
		}
		else if (CS_0024_003C_003E8__locals15.assemblyType == FEOOMPCBKJL.Replace)
		{
			MHCKECCEIAH.OONELAGKPLO(KMCPEAMJALF.gameObject, 1u).onClick = (GameObject go) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF5*/;
			};
		}
		CHEADINBPPA = true;
	}

	private void HJJLBPDOKIP(uint LHGKAOAFCJL)
	{
		bool flag = IPOOJMGOLIE.DGNFHLBIGKF();
		bool flag2 = Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE(FDGECOLAGLO);
		HNPDKPBBNJF.EJIOKCJNFOL(JHINHCEGENH, flag & flag2);
		bool flag3 = Singleton<IPOOJMGOLIE>.Instance.ABOHPALDHKG(FDGECOLAGLO);
		HNPDKPBBNJF.EJIOKCJNFOL(ECEHPDFLCOG, flag3);
		if (flag3)
		{
			int num = Singleton<IPOOJMGOLIE>.Instance.HBMJNAPLJLG(FDGECOLAGLO);
			uint num2 = IPOOJMGOLIE.DPEDHEMHCJA(LHGKAOAFCJL);
			BFKJGDFBDJA.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(197005, $"{num}/{num2}"));
		}
	}

	public KEDDNGKIAEA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
	}

	[CompilerGenerated]
	private void NACLIAKABDG(GameObject BPHHALPPCME)
	{
		OMBIAKNEGLK();
	}

	[CompilerGenerated]
	private void HANOCFBCKPB(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE5*/;
	}

	private void BHJDPPFLDPM(LMECEJCMHGC FEGHKMHMHPE, bool FKAKNGIELCK = true, bool ENDKBHEGJFI = true, bool DACHODIJMJJ = false)
	{
		if (HMBMDLAOOCK?.AIBILHGIDKH != FEGHKMHMHPE?.AIBILHGIDKH)
		{
			PEAOJLMLKAP();
			FHDKEHCNBEM.velocity = Vector2.zero;
			FHDKEHCNBEM.verticalNormalizedPosition = 1f;
		}
		HNPDKPBBNJF.EJIOKCJNFOL(CJFGBEHPGAK, JLDANEKNAAH: false);
		BMGGKDHEGML = null;
		JAHCPALGBHD = null;
		FDGECOLAGLO = 0uL;
		if (HMBMDLAOOCK != FEGHKMHMHPE)
		{
			if (HMBMDLAOOCK != null)
			{
				HMBMDLAOOCK.AGMNODJMOBC.interactable = true;
			}
			HMBMDLAOOCK = FEGHKMHMHPE;
			HMBMDLAOOCK.AGMNODJMOBC.interactable = false;
		}
		OFJNCCMHBCJ(FEGHKMHMHPE, FKAKNGIELCK, ENDKBHEGJFI, DACHODIJMJJ);
		if (FEGHKMHMHPE != null && FEGHKMHMHPE.NBNIHALBNDM?.GBPEAPADEMG?.KJIHEGPIOPH == 4 && FEGHKMHMHPE.AIBILHGIDKH == AODAJENKGLL.Public)
		{
			FDGECOLAGLO = FEGHKMHMHPE.NBNIHALBNDM.HMGLJLNFOOC;
			NNBAGBCPKNA(FEGHKMHMHPE.NBNIHALBNDM);
			NPNNLOHLEAD();
			GJOGIDIJDIE();
			HNPDKPBBNJF.EJIOKCJNFOL(IFENNPCHPLH, JLDANEKNAAH: false);
		}
		bool dOPNDNCHIAB = FEGHKMHMHPE != null && FEGHKMHMHPE.AIBILHGIDKH == AODAJENKGLL.Public;
		KOCCAFPIGEO.HDOBCLLKPOF(dOPNDNCHIAB);
	}

	private void GDDCPFPALBI(GameObject PJIBLJBPEAO)
	{
		AMDEFBFAKCJ.MCCINIILHMP lCHDHKPOFMB = new AMDEFBFAKCJ.MCCINIILHMP(FPFOLIDNJCA, AMDEFBFAKCJ.NIOHONHKAHH.Talent);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrRecommendDialog, lCHDHKPOFMB);
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		DFGEFFMHDHA();
		if (ALLDLGDDAPO)
		{
			CKICNBEELJP();
			if (HMBMDLAOOCK != null)
			{
				JPNMILBAILH.Clear();
				EDBKFLLFFCD.Clear();
				OFJNCCMHBCJ(HMBMDLAOOCK, FKAKNGIELCK: true);
			}
			IBMFAMPNNBJ();
		}
		else
		{
			bool flag = !EOBHELMIIEL.GetCurrentAnimatorStateInfo(0).IsName("Set2");
			OEGHDGIJMJK();
			if (flag)
			{
				EOBHELMIIEL.ResetTrigger("Set1");
			}
		}
		BarrackHelper.JPLAOKPLEJF.DECCGFMOFKA(BKKAJGFFAHG.OverviewToTalentTree, FFCKJDNJJJE: true);
		IJGPFBPGCGD();
	}

	private void NKNMKJINDIL()
	{
		if (!ALLDLGDDAPO)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(EPMPLCGKANF, JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(DEEJGLCOMNK, JLDANEKNAAH: false);
		}
		HNPDKPBBNJF.EJIOKCJNFOL(DIFDOJCCIPN, ALLDLGDDAPO);
		HNPDKPBBNJF.EJIOKCJNFOL(KIEAENCEMAE, !ALLDLGDDAPO);
		HNPDKPBBNJF.EJIOKCJNFOL(FALPOOIHGPA, ALLDLGDDAPO);
		HNPDKPBBNJF.EJIOKCJNFOL(AKINEKMDNKM, !ALLDLGDDAPO);
		if (!ALLDLGDDAPO)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(CJEOKHAFCNO, JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(KOFEJMABFOE, JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(BCPCDINJNFA, JLDANEKNAAH: false);
		}
		HNPDKPBBNJF.EJIOKCJNFOL(GOCNKEIBCMD, !ALLDLGDDAPO);
		HNPDKPBBNJF.EJIOKCJNFOL(EJHOOJKGKLF, ALLDLGDDAPO);
		HNPDKPBBNJF.EJIOKCJNFOL(KAONAEFAAJP, !ALLDLGDDAPO);
		BLBLMNGFKMF();
	}

	private void BBNPMLJMIIM(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrTalentSetDialog);
	}

	private void JDCDBANLCCB()
	{
		ComScreenItemV2Talent kOCCAFPIGEO = KOCCAFPIGEO;
		if ((object)kOCCAFPIGEO != null && kOCCAFPIGEO.CCDPNAIOCOO())
		{
			KOCCAFPIGEO.OGBKOJPOGFO();
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGunTalentAssemblyPanel);
		if (MOBMFPEBLLF)
		{
			BarrackHelper.JPLAOKPLEJF.DECCGFMOFKA(BKKAJGFFAHG.TalentTreeToOverview);
		}
	}

	private void EPMOJPKICEP()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrTalentCopyPanel, new AEKILEBJLHL.AGPMBAHBFHL
		{
			EMJMOHIDDJA = FDGECOLAGLO
		});
	}

	private void KENHJPCCCJB()
	{
		EPKCNLCKBAA = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(FPFOLIDNJCA);
	}

	private void EKIPGDPIIJE(bool JMIBAFKJDJF)
	{
		if (JMIBAFKJDJF)
		{
			EBPOFLJGDIC.IJHDOHIDJAF(MLLNNPOCEDM.transform);
			return;
		}
		EBPOFLJGDIC.LOBPLAJMABN(MLLNNPOCEDM.transform);
		EBPOFLJGDIC.DHNDPMHPEJB(PJMFIBGJDIJ);
		NKNMKJINDIL();
	}

	private void HCPCGNKLLAK(int JFDBEBMJNEE, OONLPLPJHMF EFAKEPODPEA)
	{
		LEGFIEFAFEH CS_0024_003C_003E8__locals13 = new LEGFIEFAFEH();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		if (EFAKEPODPEA == null || JFDBEBMJNEE >= JPNMILBAILH.Count)
		{
			return;
		}
		PBABGDFGAPJ pBABGDFGAPJ = JPNMILBAILH.get_Item(JFDBEBMJNEE);
		if ((CS_0024_003C_003E8__locals13.item = EFAKEPODPEA.DMLAAAJAFLL as HJLJHLLOCCF) == null)
		{
			return;
		}
		if (EFAKEPODPEA.DNGMPHCIJAM != null)
		{
			ButtonEventTriggerListener buttonEventTriggerListener = MHCKECCEIAH.DCCGIKDBLPO(EFAKEPODPEA.DNGMPHCIJAM);
			if (buttonEventTriggerListener != null)
			{
				buttonEventTriggerListener.onClick = (GameObject go) =>
				{
					CS_0024_003C_003E8__locals13._003C_003E4__this.KPGHNELCAIH(CS_0024_003C_003E8__locals13.item);
				};
			}
		}
		if (HMBMDLAOOCK == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals13.item.PKBKGFGNFBL(pBABGDFGAPJ, HMBMDLAOOCK.AIBILHGIDKH, FPFOLIDNJCA);
		CS_0024_003C_003E8__locals13.item.NKKEJDKGIKJ(BLMAOJBOADE: false);
		EDBKFLLFFCD?.Add(CS_0024_003C_003E8__locals13.item);
		if (BMGGKDHEGML != null)
		{
			bool flag = false;
			switch (HMBMDLAOOCK.AIBILHGIDKH)
			{
			case AODAJENKGLL.Private:
			case AODAJENKGLL.Sp:
				flag = FDGECOLAGLO == pBABGDFGAPJ.KOKKEMABOMA;
				break;
			case AODAJENKGLL.Public:
			case AODAJENKGLL.Love:
				flag = FDGECOLAGLO == pBABGDFGAPJ.HMGLJLNFOOC;
				break;
			}
			if (flag)
			{
				KPGHNELCAIH(CS_0024_003C_003E8__locals13.item, JKAHPKHMIFO: true);
			}
		}
		if (MNIBCAFFNNI != null)
		{
			bool flag2 = false;
			switch (HMBMDLAOOCK.AIBILHGIDKH)
			{
			case AODAJENKGLL.Private:
			case AODAJENKGLL.Sp:
				flag2 = MNIBCAFFNNI.KOKKEMABOMA == pBABGDFGAPJ.KOKKEMABOMA;
				break;
			case AODAJENKGLL.Public:
			case AODAJENKGLL.Love:
				flag2 = MNIBCAFFNNI.HMGLJLNFOOC == pBABGDFGAPJ.HMGLJLNFOOC;
				break;
			}
			if (flag2)
			{
				CS_0024_003C_003E8__locals13.item.ABDBEGAKMLM(BLMAOJBOADE: true);
				if (BMGGKDHEGML == null)
				{
					KPGHNELCAIH(CS_0024_003C_003E8__locals13.item, JKAHPKHMIFO: true);
				}
			}
			else
			{
				CS_0024_003C_003E8__locals13.item.ABDBEGAKMLM(BLMAOJBOADE: false);
			}
		}
		else
		{
			CS_0024_003C_003E8__locals13.item.ABDBEGAKMLM(BLMAOJBOADE: false);
		}
		if (BMGGKDHEGML != null || MNIBCAFFNNI != null)
		{
			return;
		}
		List<PBABGDFGAPJ> jPNMILBAILH = JPNMILBAILH;
		if (jPNMILBAILH == null || jPNMILBAILH.Count <= 0)
		{
			return;
		}
		PBABGDFGAPJ pBABGDFGAPJ2 = JPNMILBAILH.get_Item(0);
		bool flag3 = false;
		if (pBABGDFGAPJ2 != null)
		{
			switch (HMBMDLAOOCK.AIBILHGIDKH)
			{
			case AODAJENKGLL.Private:
			case AODAJENKGLL.Sp:
				flag3 = pBABGDFGAPJ2.KOKKEMABOMA == pBABGDFGAPJ.KOKKEMABOMA;
				break;
			case AODAJENKGLL.Public:
			case AODAJENKGLL.Love:
				flag3 = pBABGDFGAPJ2.HMGLJLNFOOC == pBABGDFGAPJ.HMGLJLNFOOC;
				break;
			}
		}
		if (flag3)
		{
			KPGHNELCAIH(CS_0024_003C_003E8__locals13.item, JKAHPKHMIFO: true);
		}
	}

	private void BOPDJOBFFFE(PBABGDFGAPJ DMLAAAJAFLL, Action PMBMGCJCICE, bool OOCMAFMMDKF = true)
	{
		ODCBFNIHDAJ CS_0024_003C_003E8__locals5 = new ODCBFNIHDAJ();
		CS_0024_003C_003E8__locals5.equipAction = PMBMGCJCICE;
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		if (DMLAAAJAFLL.EINHMLNLKGM == 0 || DMLAAAJAFLL.EINHMLNLKGM == FPFOLIDNJCA || !OOCMAFMMDKF)
		{
			CS_0024_003C_003E8__locals5.equipAction?.Invoke();
			return;
		}
		string jEDEDILFJAK = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(DMLAAAJAFLL.EINHMLNLKGM).NKJEENJHGMG.EFBNCCHMFCE;
		string fCMKJABEDAA = HOMJKCMHFCE.CEKDGPMKOLP(180016, jEDEDILFJAK);
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), fCMKJABEDAA, null, (object o) =>
		{
			CS_0024_003C_003E8__locals5.equipAction?.Invoke();
		}, (object o) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.CHEADINBPPA = true;
		});
	}

	private void ALLCGAMEEAG()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && NCLIFGJMABN.HMPIAHGAOHN())
		{
			NKHKCGIMGKM?.HPLJKFPDDLE(LDOCHNPEMLN.get_Item(0).IIOABMACGMK, MJCHDMEICGH: true);
		}
	}

	[CompilerGenerated]
	private unsafe void PJPNDNFGAMD(HIDInputActionBinding PEGKPGKABMP)
	{
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(int*)(nint)/*Error near IL_0004: Stack underflow*/ = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ >= -1)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (52u < 7u)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0015: Stack underflow*/>> 6;
		/*Error near IL_0015: Unknown opcode: 0xEF*/;
	}

	private void CKICNBEELJP()
	{
		GFMDHNOGLNH = Singleton<IPOOJMGOLIE>.Instance.HCPMLIJNLKP(FPFOLIDNJCA);
		MHBLFDOGIEF = Singleton<IPOOJMGOLIE>.Instance.ECKJJADAGKG(FPFOLIDNJCA);
		HDJGJEHBCOB = Singleton<IPOOJMGOLIE>.Instance.PIGNCDBJNBB(FPFOLIDNJCA);
		PJOILBIOHLA = Singleton<IPOOJMGOLIE>.Instance.POFAKEJPDJN(FPFOLIDNJCA);
		GFMDHNOGLNH = ComScreenItemV2Talent.LGCNDICBEGJ(GFMDHNOGLNH, FPFOLIDNJCA);
		MHBLFDOGIEF = ComScreenItemV2Talent.LGCNDICBEGJ(MHBLFDOGIEF, FPFOLIDNJCA);
		HDJGJEHBCOB = ComScreenItemV2Talent.LGCNDICBEGJ(HDJGJEHBCOB, FPFOLIDNJCA);
		PJOILBIOHLA = ComScreenItemV2Talent.LGCNDICBEGJ(PJOILBIOHLA, FPFOLIDNJCA);
	}

	private void DJHKBICPDNA()
	{
		int count = GPHCAEMIOJJ.Count;
		for (int i = 0; i < GPHCAEMIOJJ.Count; i++)
		{
			GPHCAEMIOJJ.get_Item(i).GEDICHJCIBN(i + 1 != count);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Talentpedia");
	}

	[CompilerGenerated]
	private void GGJLGCPDHEO(GameObject PJIBLJBPEAO)
	{
		OEGHDGIJMJK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		NKHKCGIMGKM?.EPCECPPLHCO(NDLPBGGFIIO.BMIKAFKBLKO.Hover);
	}

	private void EJEJBDEICHH()
	{
		OFJNCCMHBCJ(HMBMDLAOOCK);
	}

	private void MJLCLMHLCJE(AODAJENKGLL KMGKMBGJOCK, uint CBJNDIILHBB, ulong FJLPDJOIEAI, Action JJKNCOLEFOO = null)
	{
		CGPFNKDJNAH CS_0024_003C_003E8__locals2 = new CGPFNKDJNAH();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		Action<uint, uint, ulong, FPMEMJGMAJF> action = null;
		switch (KMGKMBGJOCK)
		{
		case AODAJENKGLL.Public:
			action = Singleton<IPOOJMGOLIE>.Instance.IBPLMPCJICB;
			break;
		case AODAJENKGLL.Love:
			action = Singleton<IPOOJMGOLIE>.Instance.BEPCMHFMMFB;
			break;
		case AODAJENKGLL.Private:
		case AODAJENKGLL.Sp:
			action = Singleton<IPOOJMGOLIE>.Instance.IADFFFCLAFA;
			break;
		default:
			LoggerHelper.Error($"[Talent] Unsupported type: {KMGKMBGJOCK}");
			return;
		}
		action?.Invoke(FPFOLIDNJCA, CBJNDIILHBB, FJLPDJOIEAI, (int rtCode) =>
		{
			if (rtCode.PDGJBGCPCDD())
			{
				CS_0024_003C_003E8__locals2.callback?.Invoke();
			}
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		KNLDCCFGPJA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Des");
		EDLAFMDLDCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BackFromList");
		EHHCDDFNJNL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Set");
		JAPJDGFGFPN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Unload");
		KMCPEAMJALF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Replace");
		FHDKEHCNBEM = EBPOFLJGDIC.GMBACJEEACH<VirtualListEx>("mVirtualList_Plugin");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		GNFHEGJOLAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLeft");
		PJMFIBGJDIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftList");
		NLDHAJNIPEN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransLeftNone");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		PLANLEMDGMC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpScreen");
		GFEGGCGACEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSlot");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		PAHGIFJBDIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PluginName");
		LHNEGEECNLH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PluginType");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		MJFBGAPPMIF = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_SkillDescription");
		IJDNAALKBEE = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mText_ItemDescription");
		GMONLKAFCIJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LeftNone");
		OHKMBHIGNEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRight");
		LJIDLHJHKPH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Right");
		EKKPOFPCBAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ListDuty");
		CJFGBEHPGAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpArrow");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		JKGDHKAEBEM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Attribute");
		PFBABGBJCEC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpArrow");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		KIEAENCEMAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RightRecommend");
		DIFDOJCCIPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftRecommend");
		AKINEKMDNKM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RightGuild");
		FALPOOIHGPA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftGuild");
		JGIFNDFNILA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAccess");
		PCIDMFNEHIK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAccessList");
		BGFJHLFOEBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftListViewport");
		EAMAENAGFLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAttributeList");
		LHLAAEDHKGI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttributeList");
		JNBGEOGAOAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTalentLv");
		PJAJKNBKOGJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTalentLv");
		IFENNPCHPLH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDevelop");
		NFEDMCDKLOO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnLock");
		OLEPEEFLBDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnLock");
		BFOOKOHMLPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItem");
		BOOENLEHLLO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EffectHint");
		IPOLCFJDAMF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TalentEffectInfo");
		HDONMDBEDGE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TalentEffectInfo");
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		KNKJNMJOFAB = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Img_Bg");
		MHEFLNCCLNO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnInfo");
		MBCGLMPIELG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLayout");
		KAONAEFAAJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PSBack");
		IJDMJKMIAKL = EBPOFLJGDIC.GMBACJEEACH<Button>("mGFPSHintContainer_BtnBackL_PS");
		PPBBCLODNPM = EBPOFLJGDIC.GMBACJEEACH<Button>("mGFPSHintContainer_BtnBack_PS");
		GOCNKEIBCMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PSBtnSel");
		EJHOOJKGKLF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PSBackL");
		HGPMGAEKBMA = EBPOFLJGDIC.GMBACJEEACH<GFPSNavigableGrid>("mGFPSNavigableGrid_GrpList");
		EPMPLCGKANF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnDevelop");
		CJEOKHAFCNO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnSet");
		KOFEJMABFOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnUnload");
		BCPCDINJNFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnReplace");
		MBNHFGHIPCJ = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindPage>("mHIDInputBindPage_GrpAccess");
		BCMPKEJBCBB = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mLuaBindingNew_GrpAccess");
		AIMGDMHHJLH = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindMainPage>("mHIDInputBindMainPage_GrpAccess");
		MKLADDAAOHL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PSBtnEffectHint");
		GLLLDDPPDHI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnAccess_PS");
		HCONJEKJMEA = EBPOFLJGDIC.GMBACJEEACH<GFPSNavigableGrid>("mGFPSNavigableGrid_GrpAccessList");
		MMLPLNAPLKN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCopy");
		DEEJGLCOMNK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnCopy");
		ECEHPDFLCOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Copy");
		BFKJGDFBDJA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CopiedTimes");
		JHINHCEGENH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CopyMark");
	}

	private NJHEFILLPKA KOLBIFDJLJC(Transform PJIBLJBPEAO)
	{
		return new NJHEFILLPKA(PJIBLJBPEAO);
	}

	protected void LLBCPDMAFPN(PBABGDFGAPJ EANMONEKEFL)
	{
		NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(EANMONEKEFL?.KOKKEMABOMA ?? 0, ignoreEmpty: true);
		LMECEJCMHGC hMBMDLAOOCK = HMBMDLAOOCK;
		if (hMBMDLAOOCK != null && hMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Public && dataById != null && dataById.KJIHEGPIOPH == 4)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(BOOENLEHLLO, JLDANEKNAAH: true);
			GBPKIOJKBPO.color = KNKJNMJOFAB.ImageColor.get_Item(1);
			HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC(592053);
			HNPDKPBBNJF.EJIOKCJNFOL(MHEFLNCCLNO, JLDANEKNAAH: false);
			return;
		}
		LMECEJCMHGC hMBMDLAOOCK2 = HMBMDLAOOCK;
		if (hMBMDLAOOCK2 != null && hMBMDLAOOCK2.AIBILHGIDKH == AODAJENKGLL.Love)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(BOOENLEHLLO, JLDANEKNAAH: true);
			if (IPOOJMGOLIE.BJDADCIAGOI(EANMONEKEFL?.KOKKEMABOMA ?? 0, FPFOLIDNJCA))
			{
				GBPKIOJKBPO.color = KNKJNMJOFAB.ImageColor.get_Item(0);
				HNPDKPBBNJF.EJIOKCJNFOL(MHEFLNCCLNO, JLDANEKNAAH: true);
				if (HMBMDLAOOCK?.NBNIHALBNDM?.HMGLJLNFOOC != (EANMONEKEFL?.HMGLJLNFOOC ?? 0))
				{
					HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC(592048);
				}
				else
				{
					HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC(592048);
				}
			}
			else
			{
				GBPKIOJKBPO.color = KNKJNMJOFAB.ImageColor.get_Item(2);
				HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC(592049);
				HNPDKPBBNJF.EJIOKCJNFOL(MHEFLNCCLNO, JLDANEKNAAH: true);
			}
		}
		else
		{
			HNPDKPBBNJF.EJIOKCJNFOL(BOOENLEHLLO, JLDANEKNAAH: false);
			Button mHEFLNCCLNO = MHEFLNCCLNO;
			LMECEJCMHGC hMBMDLAOOCK3 = HMBMDLAOOCK;
			HNPDKPBBNJF.EJIOKCJNFOL(mHEFLNCCLNO, hMBMDLAOOCK3 != null && hMBMDLAOOCK3.AIBILHGIDKH == AODAJENKGLL.Love);
		}
	}

	private void OEGHDGIJMJK(bool KLIBKJKCJHE)
	{
		ComScreenItemV2Talent kOCCAFPIGEO = KOCCAFPIGEO;
		if ((object)kOCCAFPIGEO != null && kOCCAFPIGEO.CCDPNAIOCOO())
		{
			KOCCAFPIGEO.OGBKOJPOGFO();
			return;
		}
		HNPDKPBBNJF.EJIOKCJNFOL(CJFGBEHPGAK, JLDANEKNAAH: true);
		HNPDKPBBNJF.EJIOKCJNFOL(OMBLGEKENFA, JLDANEKNAAH: true);
		HNPDKPBBNJF.EJIOKCJNFOL(EOEFCKDNDBN, JLDANEKNAAH: true);
		HNPDKPBBNJF.EJIOKCJNFOL(KNLDCCFGPJA, JLDANEKNAAH: true);
		EAFDDPFKCIO(IKNBKDJPBMC: false);
		if (KLIBKJKCJHE)
		{
			EOBHELMIIEL.SetTrigger("Set1");
		}
		if (FKNJOCFOFIK)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(OHKMBHIGNEL, JLDANEKNAAH: false);
			FKNJOCFOFIK = false;
		}
		if (HMBMDLAOOCK != null)
		{
			HMBMDLAOOCK.AGMNODJMOBC.interactable = true;
			HMBMDLAOOCK = null;
		}
		if (BMGGKDHEGML != null)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(BMGGKDHEGML.EMNHAKJEOEM, JLDANEKNAAH: false);
			BMGGKDHEGML.GNOHJDPBANK.interactable = true;
			BMGGKDHEGML = null;
			JAHCPALGBHD = null;
		}
		EJHFIAOBMIL = false;
		FDGECOLAGLO = 0uL;
		ALLDLGDDAPO = false;
		foreach (LMECEJCMHGC item in LDOCHNPEMLN)
		{
			item.DGGINIALLPJ(ALLDLGDDAPO);
			item.OOBMAFNFHCM();
		}
		foreach (LMECEJCMHGC item2 in OHPICNPKFKP)
		{
			item2.DGGINIALLPJ(ALLDLGDDAPO);
			item2.OOBMAFNFHCM();
		}
		foreach (LMECEJCMHGC item3 in NMPKJMKEANL)
		{
			item3.DGGINIALLPJ(ALLDLGDDAPO);
			item3.OOBMAFNFHCM();
		}
		foreach (LMECEJCMHGC item4 in POAFKPHHJCE)
		{
			item4.DGGINIALLPJ(ALLDLGDDAPO);
			item4.OOBMAFNFHCM();
		}
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, JDCDBANLCCB);
		NKHKCGIMGKM?.DOOGIMJCHOP(NDLPBGGFIIO.APACANAFENH.LeftStick);
		NKHKCGIMGKM?.EPCECPPLHCO(NDLPBGGFIIO.BMIKAFKBLKO.Hover);
		EBPOFLJGDIC.HONLKJDKKON(PJMFIBGJDIJ);
		NKNMKJINDIL();
		LPFBFCOJIBD();
	}

	private void GJOGIDIJDIE()
	{
		bool jLDANEKNAAH = Singleton<IPOOJMGOLIE>.Instance.ABOHPALDHKG(FDGECOLAGLO);
		HNPDKPBBNJF.EJIOKCJNFOL(DEEJGLCOMNK, jLDANEKNAAH);
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, OONLPLPJHMF FJBGLHBOJJI)
	{
		HCPCGNKLLAK(JFDBEBMJNEE, FJBGLHBOJJI);
	}

	private void OMBIAKNEGLK()
	{
		HOLPOMKHNGE?.HFFNOFBNMEE();
	}

	[CompilerGenerated]
	private void MNJAHIFIPEC(GameObject PJIBLJBPEAO)
	{
		MGOPHNFALDN(GNNMPHMIFFF: false);
	}

	private void KGJMOHCKPJE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (JAHCPALGBHD != null)
		{
			NNBAGBCPKNA(JAHCPALGBHD);
		}
	}

	private void NHIMDAIFCCM(PBABGDFGAPJ EANMONEKEFL)
	{
		HashSet<string> hashSet = IPOOJMGOLIE.OJAJJCELBOE(FPFOLIDNJCA);
		uint num = 0u;
		bool flag = IPOOJMGOLIE.BJDADCIAGOI(EANMONEKEFL.KOKKEMABOMA, FPFOLIDNJCA);
		foreach (PBABGDFGAPJ.LFILCKEGNGK item in EANMONEKEFL.KFPPJIJGNHI)
		{
			if (num >= PPLOKJCGEDL.Count)
			{
				PPLOKJCGEDL.Add(new PGBHFBFOJID(LHLAAEDHKGI.GHHMGPGKEBD()));
			}
			PGBHFBFOJID pGBHFBFOJID = PPLOKJCGEDL.get_Item((int)num);
			DevelopProperty iHCHOJFOAAJ = (DevelopProperty)item.IHCHOJFOAAJ;
			DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(iHCHOJFOAAJ.ToString());
			pGBHFBFOJID.MHCBHMHCEJC(dOJMNCEFIOO?.JNBNDPLPCHO?.EFBNCCHMFCE ?? "");
			double iDAHIFJIBNO = item.IDAHIFJIBNO;
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(FPFOLIDNJCA);
			float num2 = 0f;
			float num3 = 0f;
			if (flag)
			{
				num2 = Singleton<IPOOJMGOLIE>.Instance.KGFHPDHBDJB(eOICOPLMKAL.GNJKHHNHNDO.IKFEJIEOGIP);
			}
			num3 = Singleton<IPOOJMGOLIE>.Instance.OHNLDDILOGA();
			pGBHFBFOJID.HEFNMPNECFI(Singleton<IPOOJMGOLIE>.Instance.NLMHALJJMJO(item.IHCHOJFOAAJ, Mathf.Ceil((float)(iDAHIFJIBNO * (1.0 + (double)num2)))), num2 > 0f);
			pGBHFBFOJID.MMKGGBLDOPP(JMIBAFKJDJF: true);
			pGBHFBFOJID.LFKIBFBHCEK(HAMJCPFIONN: true);
			pGBHFBFOJID.ECBLHLCPHJH(iDAHIFJIBNO, iDAHIFJIBNO * (double)(1f + num3), Mathf.Ceil((float)(iDAHIFJIBNO * (1.0 + (double)num2))));
			if (dOJMNCEFIOO != null)
			{
				dOJMNCEFIOO.MGAHHAMNLIM.FOAONKGEGFK(out var EFKLPICPEEE);
				pGBHFBFOJID.JNPPEMAIADP(hashSet.Contains(EFKLPICPEEE.ToString()));
			}
			else
			{
				pGBHFBFOJID.JNPPEMAIADP(NEKLDPPKGEA: false);
			}
			pGBHFBFOJID.MJCGNPKCEIG(ANAAOEDCDAA: false);
			pGBHFBFOJID.FJCKNDEFDKB();
			num++;
		}
		for (uint num4 = num; num4 < PPLOKJCGEDL.Count; num4++)
		{
			PPLOKJCGEDL.get_Item((int)num4).BNMIMODLHDJ();
		}
	}

	private void HCLLJPONEBJ()
	{
		uint num = Singleton<IPOOJMGOLIE>.Instance.HCEGCNDCCKC(FPFOLIDNJCA);
		List<PBABGDFGAPJ> list = Singleton<IPOOJMGOLIE>.Instance.FBGJHMAOIOL(FPFOLIDNJCA);
		switch (num)
		{
		case 0u:
			foreach (LMECEJCMHGC item in LDOCHNPEMLN)
			{
				item.AGHHMENBCAK(IDJOLHPECMD: false);
			}
			break;
		case 1u:
		{
			int index = 0;
			for (int j = 0; j < LDOCHNPEMLN.Count; j++)
			{
				LMECEJCMHGC lMECEJCMHGC2 = LDOCHNPEMLN.get_Item(j);
				if (j == 1)
				{
					PBABGDFGAPJ jGAMHBIMEAL2 = list.get_Item(index);
					lMECEJCMHGC2.AGHHMENBCAK(IDJOLHPECMD: true);
					lMECEJCMHGC2.PKBKGFGNFBL(AODAJENKGLL.Private, jGAMHBIMEAL2, FPFOLIDNJCA, j);
				}
				else
				{
					lMECEJCMHGC2.AGHHMENBCAK(IDJOLHPECMD: false);
				}
			}
			break;
		}
		case 2u:
		{
			int num3 = 0;
			for (int k = 0; k < LDOCHNPEMLN.Count; k++)
			{
				LMECEJCMHGC lMECEJCMHGC3 = LDOCHNPEMLN.get_Item(k);
				if (k != 1)
				{
					PBABGDFGAPJ jGAMHBIMEAL3 = list.get_Item(num3);
					lMECEJCMHGC3.AGHHMENBCAK(IDJOLHPECMD: true);
					lMECEJCMHGC3.PKBKGFGNFBL(AODAJENKGLL.Private, jGAMHBIMEAL3, FPFOLIDNJCA, k);
					num3++;
				}
				else
				{
					lMECEJCMHGC3.AGHHMENBCAK(IDJOLHPECMD: false);
				}
			}
			break;
		}
		case 3u:
		{
			int num2 = 0;
			for (int i = 0; i < LDOCHNPEMLN.Count; i++)
			{
				LMECEJCMHGC lMECEJCMHGC = LDOCHNPEMLN.get_Item(i);
				PBABGDFGAPJ jGAMHBIMEAL = list.get_Item(num2);
				lMECEJCMHGC.AGHHMENBCAK(IDJOLHPECMD: true);
				lMECEJCMHGC.PKBKGFGNFBL(AODAJENKGLL.Private, jGAMHBIMEAL, FPFOLIDNJCA, i);
				num2++;
			}
			break;
		}
		}
		uint num4 = Singleton<IPOOJMGOLIE>.Instance.INFJEKFNNBM(FPFOLIDNJCA);
		List<PBABGDFGAPJ> list2 = Singleton<IPOOJMGOLIE>.Instance.KMPCDHOCGAN(FPFOLIDNJCA);
		if (list2.Count == 0)
		{
			for (int l = 0; l < num4; l++)
			{
				list2.Add(new PBABGDFGAPJ(FPFOLIDNJCA, 0u, 0uL, 0uL));
			}
		}
		switch (num4)
		{
		case 0u:
			foreach (LMECEJCMHGC item2 in NMPKJMKEANL)
			{
				item2.AGHHMENBCAK(IDJOLHPECMD: false);
			}
			break;
		case 1u:
		{
			int index2 = 0;
			for (int m = 0; m < NMPKJMKEANL.Count; m++)
			{
				LMECEJCMHGC lMECEJCMHGC4 = NMPKJMKEANL.get_Item(m);
				if (m == 0)
				{
					if (list2.Count > 0)
					{
						PBABGDFGAPJ jGAMHBIMEAL4 = list2.get_Item(index2);
						lMECEJCMHGC4.AGHHMENBCAK(IDJOLHPECMD: true);
						lMECEJCMHGC4.PKBKGFGNFBL(AODAJENKGLL.Sp, jGAMHBIMEAL4, FPFOLIDNJCA, m);
					}
					else
					{
						lMECEJCMHGC4.AGHHMENBCAK(IDJOLHPECMD: false);
					}
				}
				else
				{
					lMECEJCMHGC4.AGHHMENBCAK(IDJOLHPECMD: false);
				}
			}
			break;
		}
		}
		uint num5 = Singleton<IPOOJMGOLIE>.Instance.LOLJLANAIAB(FPFOLIDNJCA);
		List<PBABGDFGAPJ> list3 = Singleton<IPOOJMGOLIE>.Instance.LAKGLEMNPJH(FPFOLIDNJCA);
		switch (num5)
		{
		case 0u:
			foreach (LMECEJCMHGC item3 in OHPICNPKFKP)
			{
				item3.AGHHMENBCAK(IDJOLHPECMD: false);
			}
			break;
		case 1u:
		{
			int index3 = 0;
			for (int num7 = 0; num7 < OHPICNPKFKP.Count; num7++)
			{
				LMECEJCMHGC lMECEJCMHGC6 = OHPICNPKFKP.get_Item(num7);
				if (num7 == 1)
				{
					PBABGDFGAPJ jGAMHBIMEAL6 = list3.get_Item(index3);
					lMECEJCMHGC6.AGHHMENBCAK(IDJOLHPECMD: true);
					lMECEJCMHGC6.PKBKGFGNFBL(AODAJENKGLL.Public, jGAMHBIMEAL6, FPFOLIDNJCA, num7);
				}
				else
				{
					lMECEJCMHGC6.AGHHMENBCAK(IDJOLHPECMD: false);
				}
			}
			break;
		}
		case 2u:
		{
			int num8 = 0;
			for (int num9 = 0; num9 < OHPICNPKFKP.Count; num9++)
			{
				LMECEJCMHGC lMECEJCMHGC7 = OHPICNPKFKP.get_Item(num9);
				if (num9 != 1)
				{
					PBABGDFGAPJ jGAMHBIMEAL7 = list3.get_Item(num8);
					lMECEJCMHGC7.AGHHMENBCAK(IDJOLHPECMD: true);
					lMECEJCMHGC7.PKBKGFGNFBL(AODAJENKGLL.Public, jGAMHBIMEAL7, FPFOLIDNJCA, num9);
					num8++;
				}
				else
				{
					lMECEJCMHGC7.AGHHMENBCAK(IDJOLHPECMD: false);
				}
			}
			break;
		}
		case 3u:
		{
			int num6 = 0;
			for (int n = 0; n < OHPICNPKFKP.Count; n++)
			{
				LMECEJCMHGC lMECEJCMHGC5 = OHPICNPKFKP.get_Item(n);
				PBABGDFGAPJ jGAMHBIMEAL5 = list3.get_Item(num6);
				lMECEJCMHGC5.PKBKGFGNFBL(AODAJENKGLL.Public, jGAMHBIMEAL5, FPFOLIDNJCA, n);
				lMECEJCMHGC5.AGHHMENBCAK(IDJOLHPECMD: true);
				num6++;
			}
			break;
		}
		}
		uint num10 = Singleton<IPOOJMGOLIE>.Instance.IGGAHHKKLLE(FPFOLIDNJCA);
		List<PBABGDFGAPJ> list4 = Singleton<IPOOJMGOLIE>.Instance.CEJGGNLIELC(FPFOLIDNJCA);
		if (num10 == 0)
		{
			foreach (LMECEJCMHGC item4 in POAFKPHHJCE)
			{
				item4.AGHHMENBCAK(IDJOLHPECMD: false);
			}
			return;
		}
		LMECEJCMHGC lMECEJCMHGC8 = POAFKPHHJCE.get_Item(0);
		lMECEJCMHGC8.AGHHMENBCAK(IDJOLHPECMD: true);
		lMECEJCMHGC8.PKBKGFGNFBL(AODAJENKGLL.Love, list4.get_Item(0), FPFOLIDNJCA, 0);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		DFGEFFMHDHA();
	}

	private void DFGEFFMHDHA()
	{
		if (!AOBCONKLOCP)
		{
			AOBCONKLOCP = true;
			KENHJPCCCJB();
			KKOJEEEEBCL();
			EAFDDPFKCIO(IKNBKDJPBMC: false);
			HNPDKPBBNJF.EJIOKCJNFOL(JKGDHKAEBEM, JLDANEKNAAH: true);
			HCLLJPONEBJ();
			BFFLFHOOIEF = false;
			Singleton<MessageSystemEx>.Instance.AddListener(1955u, PGLGEEPGDHF);
		}
	}

	[CompilerGenerated]
	private void LGMEBKNLHAM(GameObject PJIBLJBPEAO)
	{
		JDCDBANLCCB();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		IJGPFBPGCGD();
	}

	private void DEOOPADJNJA()
	{
		if (JPNMILBAILH.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < JPNMILBAILH.Count; i++)
		{
			PBABGDFGAPJ pBABGDFGAPJ = JPNMILBAILH.get_Item(i);
			if (BMGGKDHEGML != null)
			{
				bool flag = false;
				if (HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Private || HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Sp)
				{
					flag = FDGECOLAGLO == pBABGDFGAPJ.KOKKEMABOMA;
				}
				else if (HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Public)
				{
					flag = FDGECOLAGLO == pBABGDFGAPJ.HMGLJLNFOOC;
				}
				if (!flag)
				{
					continue;
				}
				int num = i;
				if (JPNMILBAILH.Count > 15)
				{
					if (num > JPNMILBAILH.Count - 12)
					{
						num = JPNMILBAILH.Count - 12;
					}
					GBLMPMMILEK(num, CGHPPHEPHGK: true);
				}
				NNBAGBCPKNA(JPNMILBAILH.get_Item(num));
			}
			else
			{
				if (MNIBCAFFNNI == null)
				{
					continue;
				}
				bool flag2 = false;
				if (HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Private || HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Sp)
				{
					flag2 = MNIBCAFFNNI.KOKKEMABOMA == pBABGDFGAPJ.KOKKEMABOMA;
				}
				else if (HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Public || HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Love)
				{
					flag2 = MNIBCAFFNNI.HMGLJLNFOOC == pBABGDFGAPJ.HMGLJLNFOOC;
				}
				if (!flag2)
				{
					continue;
				}
				int num2 = i;
				NNBAGBCPKNA(JPNMILBAILH.get_Item(num2));
				if (JPNMILBAILH.Count > 15)
				{
					if (num2 > JPNMILBAILH.Count - 12)
					{
						num2 = JPNMILBAILH.Count - 12;
						GBLMPMMILEK(num2, CGHPPHEPHGK: true);
					}
					else
					{
						num2 = ((num2 - 3 >= 0) ? (num2 - 3) : 0);
						GBLMPMMILEK(num2, CGHPPHEPHGK: true);
					}
				}
			}
		}
		if (BMGGKDHEGML == null && MNIBCAFFNNI == null)
		{
			GBLMPMMILEK(0, CGHPPHEPHGK: true);
			NNBAGBCPKNA(JPNMILBAILH.get_Item(0));
		}
	}

	private void MEKAHLFFJLN(PBABGDFGAPJ EANMONEKEFL, bool JGDLOMPJKBM = false)
	{
		HashSet<string> hashSet = IPOOJMGOLIE.OJAJJCELBOE(FPFOLIDNJCA);
		uint iFMLAMPPHOI = (uint)(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(EANMONEKEFL.KOKKEMABOMA)?.LLHOLOLDGHL ?? 0);
		uint num = 0u;
		foreach (PBABGDFGAPJ.LFILCKEGNGK item in EANMONEKEFL.KFPPJIJGNHI)
		{
			if (num >= PPLOKJCGEDL.Count)
			{
				PPLOKJCGEDL.Add(new PGBHFBFOJID(LHLAAEDHKGI.GHHMGPGKEBD()));
			}
			PGBHFBFOJID pGBHFBFOJID = PPLOKJCGEDL.get_Item((int)num);
			DevelopProperty iHCHOJFOAAJ = (DevelopProperty)item.IHCHOJFOAAJ;
			DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(iHCHOJFOAAJ.ToString());
			pGBHFBFOJID.MHCBHMHCEJC(dOJMNCEFIOO?.JNBNDPLPCHO?.EFBNCCHMFCE ?? "", !item.PLHNNENAHCJ);
			pGBHFBFOJID.HEFNMPNECFI(Singleton<IPOOJMGOLIE>.Instance.NLMHALJJMJO(item.IHCHOJFOAAJ, item.IDAHIFJIBNO), item.FKJOBBPFAAL > 0.0);
			pGBHFBFOJID.MMKGGBLDOPP(JMIBAFKJDJF: true);
			pGBHFBFOJID.LFKIBFBHCEK(JGDLOMPJKBM);
			if (JGDLOMPJKBM)
			{
				pGBHFBFOJID.ECBLHLCPHJH(item.IDPNPHKPLCG, item.KFPGPPJLOMA, item.IDAHIFJIBNO);
			}
			pGBHFBFOJID.MJCGNPKCEIG(ANAAOEDCDAA: false);
			if (dOJMNCEFIOO != null)
			{
				dOJMNCEFIOO.MGAHHAMNLIM.FOAONKGEGFK(out var EFKLPICPEEE);
				pGBHFBFOJID.JNPPEMAIADP(hashSet.Contains(EFKLPICPEEE.ToString()));
			}
			else
			{
				pGBHFBFOJID.JNPPEMAIADP(NEKLDPPKGEA: false);
			}
			pGBHFBFOJID.FJCKNDEFDKB();
			num++;
		}
		if (num != 0)
		{
			PPLOKJCGEDL.get_Item((int)(num - 1)).GEDICHJCIBN(HAMJCPFIONN: false);
		}
		if (JGDLOMPJKBM)
		{
			for (uint num2 = num; num2 < Singleton<IPOOJMGOLIE>.Instance.CEKHPEDKAAK(iFMLAMPPHOI); num2++)
			{
				if (num >= PPLOKJCGEDL.Count)
				{
					PPLOKJCGEDL.Add(new PGBHFBFOJID(LHLAAEDHKGI.GHHMGPGKEBD()));
				}
				PGBHFBFOJID pGBHFBFOJID2 = PPLOKJCGEDL.get_Item((int)num);
				pGBHFBFOJID2.MHCBHMHCEJC(HOMJKCMHFCE.OEFJKLGKDEC(592008), GFALGCOPOFA: true);
				pGBHFBFOJID2.MMKGGBLDOPP(JMIBAFKJDJF: false);
				pGBHFBFOJID2.LFKIBFBHCEK(HAMJCPFIONN: true);
				pGBHFBFOJID2.ECBLHLCPHJH(0u, 1u);
				pGBHFBFOJID2.MJCGNPKCEIG(ANAAOEDCDAA: true);
				pGBHFBFOJID2.JNPPEMAIADP(NEKLDPPKGEA: false);
				pGBHFBFOJID2.FJCKNDEFDKB();
				num++;
			}
		}
		for (uint num3 = num; num3 < PPLOKJCGEDL.Count; num3++)
		{
			PPLOKJCGEDL.get_Item((int)num3).BNMIMODLHDJ();
		}
	}

	private void JJJFDMEIEAG(PBABGDFGAPJ EANMONEKEFL)
	{
		FDPJIMNFLAH CS_0024_003C_003E8__locals10 = new FDPJIMNFLAH();
		CS_0024_003C_003E8__locals10.pluginData = EANMONEKEFL;
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		uint lHGKAOAFCJL = CS_0024_003C_003E8__locals10.pluginData.KOKKEMABOMA;
		if (Singleton<IPOOJMGOLIE>.Instance.HNGKDAPPMPG(lHGKAOAFCJL))
		{
			if (HPGGDJDIBMF == null)
			{
				HPGGDJDIBMF = new OKMDJIKCJDH(NFEDMCDKLOO.GHHMGPGKEBD());
			}
			HPGGDJDIBMF.KFEHMMKEJLO((bool isOn) =>
			{
				if (isOn != Singleton<IPOOJMGOLIE>.Instance.OCPCPAPOHFG(CS_0024_003C_003E8__locals10.pluginData.HMGLJLNFOOC))
				{
					Singleton<IPOOJMGOLIE>.Instance.GNNEJAMMAMN(CS_0024_003C_003E8__locals10.pluginData.HMGLJLNFOOC, isOn, (int code) =>
					{
						if (code == -1000001)
						{
							CS_0024_003C_003E8__locals10._003C_003E4__this.JJJFDMEIEAG(CS_0024_003C_003E8__locals10.pluginData);
							CS_0024_003C_003E8__locals10._003C_003E4__this.OFJNCCMHBCJ(CS_0024_003C_003E8__locals10._003C_003E4__this.HMBMDLAOOCK, FKAKNGIELCK: true, ENDKBHEGJFI: false);
						}
					});
				}
			});
			HPGGDJDIBMF.NEKENOLFAJM(Singleton<IPOOJMGOLIE>.Instance.OCPCPAPOHFG(CS_0024_003C_003E8__locals10.pluginData.HMGLJLNFOOC));
			HNPDKPBBNJF.EJIOKCJNFOL(OLEPEEFLBDH, JLDANEKNAAH: true);
		}
		else
		{
			HNPDKPBBNJF.EJIOKCJNFOL(OLEPEEFLBDH, JLDANEKNAAH: false);
		}
	}

	private OONLPLPJHMF IMEGMNLEKDE()
	{
		return BFMNACHCIFA();
	}

	private void GBLMPMMILEK(int JFDBEBMJNEE, bool CGHPPHEPHGK)
	{
		PEAOJLMLKAP();
		RectTransform component = FAALMOIFKAC.GetComponent<RectTransform>();
		GridLayoutGroup component2 = component.transform.GetComponent<GridLayoutGroup>();
		float a = (component2.spacing.y + component2.cellSize.y) * (float)(JFDBEBMJNEE / 3);
		LayoutRebuilder.ForceRebuildLayoutImmediate(MBCGLMPIELG);
		float b = Mathf.Max(component.rect.height - PJMFIBGJDIJ.rect.height, 0f);
		a = Mathf.Min(a, b);
		if (CGHPPHEPHGK)
		{
			EMGHKJGHGNK = FLDPHCBCHLC.HEJEFEKHGNE(component, a, 0.5f);
		}
		else
		{
			component.anchoredPosition = new Vector2(component.anchoredPosition.x, a);
		}
	}

	[CompilerGenerated]
	private void MOONCDDEGKJ(GameObject BPHHALPPCME)
	{
		EPMOJPKICEP();
	}

	private void MCLMDBMMILG()
	{
		BFFLFHOOIEF = true;
		Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
	}

	[CompilerGenerated]
	private void FPFKFACPPNN()
	{
		if (HMBMDLAOOCK != null)
		{
			DBEHHLLLHLN.JPPLFBJKJMN = (int)HMBMDLAOOCK.AIBILHGIDKH;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(29024u, LLODOHKONNJ.NHKPCEKHMKG, new object[2]
		{
			PJOKPBJCEIJ.NEKNMNMDMGF.UIChrTalentPanel,
			true
		});
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGunTalentAssemblyPanel);
	}

	[CompilerGenerated]
	private void BMEKIDHKAAN()
	{
		EKIPGDPIIJE(JMIBAFKJDJF: false);
	}

	[CompilerGenerated]
	private unsafe void PEHBDDCACNB(HIDInputActionBinding PEGKPGKABMP)
	{
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(int*)(nint)/*Error near IL_0004: Stack underflow*/ = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ >= -1)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (52u < 7u)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0015: Stack underflow*/>> 6;
		/*Error near IL_0015: Unknown opcode: 0xEF*/;
	}

	private void IAFBCFMKDBO(AODAJENKGLL KMGKMBGJOCK, uint CBJNDIILHBB, uint GLMHFKJLMDP = 0u, uint KOKKEMABOMA = 0u, Action JJKNCOLEFOO = null)
	{
		MDLAPGPCJCA CS_0024_003C_003E8__locals2 = new MDLAPGPCJCA();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		Action<uint, uint, ulong, FPMEMJGMAJF> action = null;
		if (GLMHFKJLMDP == 0)
		{
			GLMHFKJLMDP = FPFOLIDNJCA;
		}
		switch (KMGKMBGJOCK)
		{
		case AODAJENKGLL.Public:
			action = Singleton<IPOOJMGOLIE>.Instance.IBPLMPCJICB;
			KOKKEMABOMA = 0u;
			break;
		case AODAJENKGLL.Love:
			action = Singleton<IPOOJMGOLIE>.Instance.BEPCMHFMMFB;
			KOKKEMABOMA = 0u;
			break;
		case AODAJENKGLL.Private:
		case AODAJENKGLL.Sp:
			action = Singleton<IPOOJMGOLIE>.Instance.IADFFFCLAFA;
			break;
		default:
			LoggerHelper.Error($"[Talent] Unsupported type: {KMGKMBGJOCK}");
			return;
		}
		action?.Invoke(GLMHFKJLMDP, CBJNDIILHBB, KOKKEMABOMA, (int rtCode) =>
		{
			if (rtCode.PDGJBGCPCDD())
			{
				CS_0024_003C_003E8__locals2.callback?.Invoke();
			}
		});
	}

	[CompilerGenerated]
	private void FELMDPFDNHG()
	{
		EKIPGDPIIJE(JMIBAFKJDJF: true);
	}

	private string DDMOCHKDFJL(uint LHGKAOAFCJL)
	{
		NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(LHGKAOAFCJL);
		if (dataById.BCLPJLOHLBP == 0)
		{
			return null;
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(FPFOLIDNJCA);
		List<uint> list = new List<uint>();
		list.AddRange(eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL);
		list.AddRange(eOICOPLMKAL.DHANAGEHHOM.FIBMEDLEBAH);
		if (MNIBCAFFNNI != null && list.Contains(MNIBCAFFNNI.KOKKEMABOMA))
		{
			list.Remove(MNIBCAFFNNI.KOKKEMABOMA);
		}
		bool flag = false;
		foreach (uint item in list)
		{
			if (item == LHGKAOAFCJL)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			list.Add(LHGKAOAFCJL);
		}
		EEEDIEHKNPC hEPFGNFKAMD = new EEEDIEHKNPC(eOICOPLMKAL.KKEKLOFIBOE, list, StageSide.Player1, 0L);
		return EOICOPLMKAL.JGDNDCLHBNO(dataById.BCLPJLOHLBP, null, hEPFGNFKAMD);
	}

	private void MGIDBEGBBDO(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		if (GKNNIMNMJOG)
		{
			return;
		}
		AGLOFKAFKHD obj = IHIJNGMLPPK.PGLIFEADPLM as AGLOFKAFKHD;
		DPBNLONMJDK dPBNLONMJDK = obj.JEHCLFHJGLC;
		DPBNLONMJDK dPBNLONMJDK2 = obj.BBPNELMJDOM;
		List<PBABGDFGAPJ> list = Singleton<IPOOJMGOLIE>.Instance.LAKGLEMNPJH(FPFOLIDNJCA);
		List<PBABGDFGAPJ> list2 = Singleton<IPOOJMGOLIE>.Instance.CEJGGNLIELC(FPFOLIDNJCA);
		if (dPBNLONMJDK != null && dPBNLONMJDK.OMPKIALFHKL == FPFOLIDNJCA)
		{
			for (int i = 0; i <= list.Count - 1; i++)
			{
				PBABGDFGAPJ jGAMHBIMEAL = list.get_Item(i);
				OHPICNPKFKP.get_Item(i).PKBKGFGNFBL(AODAJENKGLL.Public, jGAMHBIMEAL, FPFOLIDNJCA, i);
			}
			if (list2.Count > 0)
			{
				PBABGDFGAPJ jGAMHBIMEAL2 = list2.get_Item(0);
				POAFKPHHJCE.get_Item(0).PKBKGFGNFBL(AODAJENKGLL.Love, jGAMHBIMEAL2, FPFOLIDNJCA, 0);
			}
		}
		if (dPBNLONMJDK2 != null && dPBNLONMJDK2.OMPKIALFHKL == FPFOLIDNJCA)
		{
			for (int j = 0; j <= list.Count - 1; j++)
			{
				PBABGDFGAPJ jGAMHBIMEAL3 = list.get_Item(j);
				OHPICNPKFKP.get_Item(j).PKBKGFGNFBL(AODAJENKGLL.Public, jGAMHBIMEAL3, FPFOLIDNJCA, j);
			}
			if (list2.Count > 0)
			{
				PBABGDFGAPJ jGAMHBIMEAL4 = list2.get_Item(0);
				POAFKPHHJCE.get_Item(0).PKBKGFGNFBL(AODAJENKGLL.Love, jGAMHBIMEAL4, FPFOLIDNJCA, 0);
			}
		}
		KPGHNELCAIH(null);
		EAHJALNEPMC();
		BHJDPPFLDPM(HMBMDLAOOCK, FKAKNGIELCK: false, ENDKBHEGJFI: false);
		OJGNHMKAIFD();
	}

	[CompilerGenerated]
	private void GGJBCKBGBFA(GameObject PJIBLJBPEAO)
	{
		MCLMDBMMILG();
	}

	private void NDHGCODHKFI(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		CANHLCCADFL obj = IHIJNGMLPPK.PGLIFEADPLM as CANHLCCADFL;
		DPBNLONMJDK dPBNLONMJDK = obj.JEHCLFHJGLC;
		DPBNLONMJDK dPBNLONMJDK2 = obj.BBPNELMJDOM;
		List<PBABGDFGAPJ> list = Singleton<IPOOJMGOLIE>.Instance.LAKGLEMNPJH(FPFOLIDNJCA);
		List<PBABGDFGAPJ> list2 = Singleton<IPOOJMGOLIE>.Instance.CEJGGNLIELC(FPFOLIDNJCA);
		if (dPBNLONMJDK != null && dPBNLONMJDK.OMPKIALFHKL == FPFOLIDNJCA)
		{
			for (int i = 0; i <= list.Count - 1; i++)
			{
				PBABGDFGAPJ jGAMHBIMEAL = list.get_Item(i);
				OHPICNPKFKP.get_Item(i).PKBKGFGNFBL(AODAJENKGLL.Public, jGAMHBIMEAL, FPFOLIDNJCA, i);
			}
			if (list2.Count > 0)
			{
				PBABGDFGAPJ jGAMHBIMEAL2 = list2.get_Item(0);
				POAFKPHHJCE.get_Item(0).PKBKGFGNFBL(AODAJENKGLL.Love, jGAMHBIMEAL2, FPFOLIDNJCA, 0);
			}
		}
		if (dPBNLONMJDK2 != null && dPBNLONMJDK2.OMPKIALFHKL == FPFOLIDNJCA)
		{
			for (int j = 0; j <= list.Count - 1; j++)
			{
				PBABGDFGAPJ jGAMHBIMEAL3 = list.get_Item(j);
				OHPICNPKFKP.get_Item(j).PKBKGFGNFBL(AODAJENKGLL.Public, jGAMHBIMEAL3, FPFOLIDNJCA, j);
			}
			if (list2.Count > 0)
			{
				PBABGDFGAPJ jGAMHBIMEAL4 = list2.get_Item(0);
				POAFKPHHJCE.get_Item(0).PKBKGFGNFBL(AODAJENKGLL.Love, jGAMHBIMEAL4, FPFOLIDNJCA, 0);
			}
		}
		KPGHNELCAIH(null);
		EAHJALNEPMC();
		BHJDPPFLDPM(HMBMDLAOOCK, FKAKNGIELCK: false, ENDKBHEGJFI: false);
		OJGNHMKAIFD();
	}

	private void NPNNLOHLEAD()
	{
		if (HMBMDLAOOCK.NBNIHALBNDM.KOKKEMABOMA == 0)
		{
			IDKBFFLKBBH(FEOOMPCBKJL.Equip);
			return;
		}
		bool flag = false;
		if (HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Private || HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Sp)
		{
			flag = HMBMDLAOOCK.NBNIHALBNDM.KOKKEMABOMA == FDGECOLAGLO;
		}
		else if (HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Public || HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Love)
		{
			flag = HMBMDLAOOCK.NBNIHALBNDM.HMGLJLNFOOC == FDGECOLAGLO;
		}
		IDKBFFLKBBH(flag ? FEOOMPCBKJL.Unload : FEOOMPCBKJL.Replace);
	}

	private void GCFBMIEJGIM(List<PBABGDFGAPJ> NMADCNHILHG)
	{
		if (KOCCAFPIGEO == null)
		{
			KOCCAFPIGEO = Singleton<NNHAJKKJGGJ>.Instance.GBLMBAAFIIM(PLANLEMDGMC.gameObject, NMADCNHILHG, EJEJBDEICHH, null, MJFOEKIIKNI: true);
			KOCCAFPIGEO.GFAECFADMHI(() =>
			{
				EKIPGDPIIJE(JMIBAFKJDJF: true);
			});
			KOCCAFPIGEO.LNIMLDKACDE(() =>
			{
				EKIPGDPIIJE(JMIBAFKJDJF: false);
			});
			KOCCAFPIGEO.EEPHCCGGNCD(DNKBNPIIJHJ: true);
			KOCCAFPIGEO.ForbidSort = true;
			KOCCAFPIGEO.KFIGJMOKPJI(() =>
			{
				BMGGKDHEGML = null;
				MNIBCAFFNNI = null;
			});
		}
		ComScreenItemV2Talent kOCCAFPIGEO = KOCCAFPIGEO;
		uint fPFOLIDNJCA = FPFOLIDNJCA;
		LMECEJCMHGC hMBMDLAOOCK = HMBMDLAOOCK;
		kOCCAFPIGEO.EOGJCKMBCNF(fPFOLIDNJCA, hMBMDLAOOCK != null && hMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Public);
		KOCCAFPIGEO.ELJBEGGFCNM(NMADCNHILHG);
		ComScreenItemV2Talent kOCCAFPIGEO2 = KOCCAFPIGEO;
		LMECEJCMHGC hMBMDLAOOCK2 = HMBMDLAOOCK;
		kOCCAFPIGEO2.ForbidFilter = hMBMDLAOOCK2 == null || hMBMDLAOOCK2.AIBILHGIDKH != AODAJENKGLL.Public;
		KOCCAFPIGEO.FFOAIPMKOKF();
		ComScreenItemV2Talent kOCCAFPIGEO3 = KOCCAFPIGEO;
		LMECEJCMHGC hMBMDLAOOCK3 = HMBMDLAOOCK;
		kOCCAFPIGEO3.HDOBCLLKPOF(hMBMDLAOOCK3 != null && hMBMDLAOOCK3.AIBILHGIDKH == AODAJENKGLL.Public);
	}

	[CompilerGenerated]
	private void KPHGAFPEJJO(HIDInputActionBinding PEGKPGKABMP)
	{
		if (LKFGLPFKHPO && ALLDLGDDAPO)
		{
			LCJDDBPEHGD(NMBFAHLNFFF: true);
			BCMPKEJBCBB.DHNDPMHPEJB(HCONJEKJMEA.transform);
			BCMPKEJBCBB.KNLHDKELCAF(HCONJEKJMEA.transform);
			BLBLMNGFKMF();
		}
	}

	private void LFMIBBIFDFM()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrTalentDevelopPanel, new BBOMGOMKJHF.NLGKFNEOBOH
		{
			EEKPIJAHOFK = FDGECOLAGLO,
			OMPKIALFHKL = FPFOLIDNJCA
		});
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		HNPDKPBBNJF.EJIOKCJNFOL(GNFHEGJOLAO, JLDANEKNAAH: false);
		HNPDKPBBNJF.EJIOKCJNFOL(OHKMBHIGNEL, JLDANEKNAAH: false);
		HNPDKPBBNJF.EJIOKCJNFOL(OMBLGEKENFA, JLDANEKNAAH: true);
		HNPDKPBBNJF.EJIOKCJNFOL(EOEFCKDNDBN, JLDANEKNAAH: true);
		HNPDKPBBNJF.EJIOKCJNFOL(KNLDCCFGPJA, JLDANEKNAAH: true);
		HNPDKPBBNJF.EJIOKCJNFOL(CJFGBEHPGAK, JLDANEKNAAH: true);
		FPFOLIDNJCA = 0u;
		HMBMDLAOOCK = null;
		BMGGKDHEGML = null;
		JAHCPALGBHD = null;
		EJHFIAOBMIL = false;
		FDGECOLAGLO = 0uL;
		MNIBCAFFNNI = null;
		PEAOJLMLKAP();
		foreach (LMECEJCMHGC item in LDOCHNPEMLN)
		{
			item.MHEEICBDOEE();
		}
		foreach (LMECEJCMHGC item2 in OHPICNPKFKP)
		{
			item2.MHEEICBDOEE();
		}
		foreach (LMECEJCMHGC item3 in NMPKJMKEANL)
		{
			item3.MHEEICBDOEE();
		}
		foreach (LMECEJCMHGC item4 in POAFKPHHJCE)
		{
			item4.MHEEICBDOEE();
		}
		if (KOCCAFPIGEO != null)
		{
			KOCCAFPIGEO.MHEEICBDOEE();
		}
		foreach (NJHEFILLPKA item5 in GPHCAEMIOJJ)
		{
			item5.MHEEICBDOEE();
		}
		foreach (PGBHFBFOJID item6 in PPLOKJCGEDL)
		{
			item6.MHEEICBDOEE();
		}
		foreach (BNJNAAKCNJE item7 in EBMMJDCGDKA)
		{
			item7.MHEEICBDOEE();
		}
		GPHCAEMIOJJ.Clear();
		PPLOKJCGEDL.Clear();
		JPNMILBAILH.Clear();
		EDBKFLLFFCD.Clear();
		LDOCHNPEMLN.Clear();
		OHPICNPKFKP.Clear();
		NMPKJMKEANL.Clear();
		POAFKPHHJCE.Clear();
		EBMMJDCGDKA.Clear();
		ALLDLGDDAPO = false;
		FKNJOCFOFIK = false;
		CHEADINBPPA = false;
		EOBHELMIIEL = null;
		KOCCAFPIGEO = null;
		ELNGCLPBOGN.MHEEICBDOEE();
		GJBCPBGGIMI.MHEEICBDOEE();
		LMBGJOCKGBF.MHEEICBDOEE();
		HIJEJFLAHFO.MHEEICBDOEE();
		GBPEFMJDKHG.MHEEICBDOEE();
		JNGPLDNNDKN?.MHEEICBDOEE();
		BHOEBGGMMPJ?.MHEEICBDOEE();
		HPGGDJDIBMF?.MHEEICBDOEE();
		HOLPOMKHNGE?.MHEEICBDOEE();
		BFFLFHOOIEF = false;
		AOBCONKLOCP = false;
		OABOBCLPHDI = false;
		Singleton<MessageSystemEx>.Instance.RemoveListener(1955u, PGLGEEPGDHF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(39000u, DAKAAHGMPKL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(38001u, MGIDBEGBBDO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(38002u, NDHGCODHKFI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(38003u, KGJMOHCKPJE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1957u, MEOMEKIEHAO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1958u, MEOMEKIEHAO);
	}

	private void LCJDDBPEHGD(bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			AIMGDMHHJLH.LOBPLAJMABN();
			return;
		}
		EIDPDFOLFJB();
		AIMGDMHHJLH.IJHDOHIDJAF();
	}

	private void KKOJEEEEBCL()
	{
		List<PBABGDFGAPJ> list = Singleton<IPOOJMGOLIE>.Instance.FBGJHMAOIOL(FPFOLIDNJCA);
		List<PBABGDFGAPJ> list2 = Singleton<IPOOJMGOLIE>.Instance.LAKGLEMNPJH(FPFOLIDNJCA);
		List<PBABGDFGAPJ> list3 = Singleton<IPOOJMGOLIE>.Instance.KMPCDHOCGAN(FPFOLIDNJCA);
		List<PBABGDFGAPJ> list4 = Singleton<IPOOJMGOLIE>.Instance.CEJGGNLIELC(FPFOLIDNJCA);
		NKHKCGIMGKM = new PCNIPMMOGML(GFEGGCGACEL);
		for (int i = 0; i <= list.Count - 1; i++)
		{
			HLONONFCLOC CS_0024_003C_003E8__locals35 = new HLONONFCLOC();
			CS_0024_003C_003E8__locals35._003C_003E4__this = this;
			PBABGDFGAPJ jGAMHBIMEAL = list.get_Item(i);
			CS_0024_003C_003E8__locals35.slotItem = null;
			switch (i)
			{
			case 0:
				CS_0024_003C_003E8__locals35.slotItem = new LMECEJCMHGC(NKHKCGIMGKM.IPMANPEHFHB);
				break;
			case 1:
				CS_0024_003C_003E8__locals35.slotItem = new LMECEJCMHGC(NKHKCGIMGKM.OGNMENKIENP);
				break;
			case 2:
				CS_0024_003C_003E8__locals35.slotItem = new LMECEJCMHGC(NKHKCGIMGKM.INODEPNDANC);
				break;
			}
			CS_0024_003C_003E8__locals35.slotItem.PKBKGFGNFBL(AODAJENKGLL.Private, jGAMHBIMEAL, FPFOLIDNJCA, i);
			MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals35.slotItem.NMMIKDALPMB.gameObject).onClick = (GameObject o) =>
			{
				bool flag = CS_0024_003C_003E8__locals35.slotItem.AIBILHGIDKH != CS_0024_003C_003E8__locals35._003C_003E4__this.HMBMDLAOOCK?.AIBILHGIDKH;
				CS_0024_003C_003E8__locals35._003C_003E4__this.BHJDPPFLDPM(CS_0024_003C_003E8__locals35.slotItem, flag, ENDKBHEGJFI: true, flag);
			};
			LDOCHNPEMLN.Add(CS_0024_003C_003E8__locals35.slotItem);
		}
		for (int num = 0; num <= list2.Count - 1; num++)
		{
			EDFCDHECDFP CS_0024_003C_003E8__locals39 = new EDFCDHECDFP();
			CS_0024_003C_003E8__locals39._003C_003E4__this = this;
			PBABGDFGAPJ jGAMHBIMEAL2 = list2.get_Item(num);
			CS_0024_003C_003E8__locals39.slotItem = null;
			switch (num)
			{
			case 0:
				CS_0024_003C_003E8__locals39.slotItem = new LMECEJCMHGC(NKHKCGIMGKM.POBIIJJBFAN);
				break;
			case 1:
				CS_0024_003C_003E8__locals39.slotItem = new LMECEJCMHGC(NKHKCGIMGKM.JAIEIDKCBCO);
				break;
			case 2:
				CS_0024_003C_003E8__locals39.slotItem = new LMECEJCMHGC(NKHKCGIMGKM.NIDDBGMIHNL);
				break;
			}
			CS_0024_003C_003E8__locals39.slotItem.PKBKGFGNFBL(AODAJENKGLL.Public, jGAMHBIMEAL2, FPFOLIDNJCA, num);
			MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals39.slotItem.NMMIKDALPMB.gameObject).onClick = (GameObject o) =>
			{
				bool flag = CS_0024_003C_003E8__locals39.slotItem.AIBILHGIDKH != CS_0024_003C_003E8__locals39._003C_003E4__this.HMBMDLAOOCK?.AIBILHGIDKH;
				CS_0024_003C_003E8__locals39._003C_003E4__this.BHJDPPFLDPM(CS_0024_003C_003E8__locals39.slotItem, flag, ENDKBHEGJFI: true, flag);
			};
			OHPICNPKFKP.Add(CS_0024_003C_003E8__locals39.slotItem);
		}
		if (Singleton<IPOOJMGOLIE>.Instance.ENAENGCPDAH(FPFOLIDNJCA) != 0)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(NKHKCGIMGKM.LKKFBJMLGOL.gameObject, JLDANEKNAAH: true);
			HNPDKPBBNJF.EJIOKCJNFOL(NKHKCGIMGKM.CBOKEEKHNJB.gameObject, JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(NKHKCGIMGKM.GEHCOJGOIJE.gameObject, JLDANEKNAAH: true);
			HNPDKPBBNJF.EJIOKCJNFOL(NKHKCGIMGKM.BMFJJPHDPPN.gameObject, JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(NKHKCGIMGKM.NDAAGABNOLK.gameObject, JLDANEKNAAH: false);
			if (list3.Count == 0)
			{
				uint num2 = Singleton<IPOOJMGOLIE>.Instance.INFJEKFNNBM(FPFOLIDNJCA);
				for (int num3 = 0; num3 < num2; num3++)
				{
					list3.Add(new PBABGDFGAPJ(FPFOLIDNJCA, 0u, 0uL, 0uL));
				}
			}
			for (int num4 = 0; num4 <= list3.Count - 1; num4++)
			{
				EJHLPOLLOHK CS_0024_003C_003E8__locals43 = new EJHLPOLLOHK();
				CS_0024_003C_003E8__locals43._003C_003E4__this = this;
				PBABGDFGAPJ jGAMHBIMEAL3 = list3.get_Item(num4);
				CS_0024_003C_003E8__locals43.slotItem = null;
				if (num4 == 0)
				{
					CS_0024_003C_003E8__locals43.slotItem = new LMECEJCMHGC(NKHKCGIMGKM.LKKFBJMLGOL);
				}
				CS_0024_003C_003E8__locals43.slotItem.PKBKGFGNFBL(AODAJENKGLL.Sp, jGAMHBIMEAL3, FPFOLIDNJCA, num4);
				MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals43.slotItem.NMMIKDALPMB.gameObject).onClick = (GameObject o) =>
				{
					bool flag = CS_0024_003C_003E8__locals43.slotItem.AIBILHGIDKH != CS_0024_003C_003E8__locals43._003C_003E4__this.HMBMDLAOOCK?.AIBILHGIDKH;
					CS_0024_003C_003E8__locals43._003C_003E4__this.BHJDPPFLDPM(CS_0024_003C_003E8__locals43.slotItem, flag, ENDKBHEGJFI: true, flag);
				};
				NMPKJMKEANL.Add(CS_0024_003C_003E8__locals43.slotItem);
			}
		}
		else
		{
			HNPDKPBBNJF.EJIOKCJNFOL(NKHKCGIMGKM.LKKFBJMLGOL.gameObject, JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(NKHKCGIMGKM.CBOKEEKHNJB.gameObject, JLDANEKNAAH: true);
			HNPDKPBBNJF.EJIOKCJNFOL(NKHKCGIMGKM.GEHCOJGOIJE.gameObject, JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(NKHKCGIMGKM.BMFJJPHDPPN.gameObject, JLDANEKNAAH: true);
			HNPDKPBBNJF.EJIOKCJNFOL(NKHKCGIMGKM.NDAAGABNOLK.gameObject, JLDANEKNAAH: true);
			Button component = NKHKCGIMGKM.NDAAGABNOLK.GetComponent<Button>();
			if (component != null)
			{
				component.onClick.RemoveAllListeners();
				component.onClick.AddListener(FIPHELGEJOM);
			}
		}
		if (list4.Count > 0)
		{
			KOIEHEIKPNG CS_0024_003C_003E8__locals47 = new KOIEHEIKPNG();
			CS_0024_003C_003E8__locals47._003C_003E4__this = this;
			PBABGDFGAPJ jGAMHBIMEAL4 = list4.get_Item(0);
			CS_0024_003C_003E8__locals47.slotItem = null;
			CS_0024_003C_003E8__locals47.slotItem = new LMECEJCMHGC(NKHKCGIMGKM.CPAJDHMFDJP);
			CS_0024_003C_003E8__locals47.slotItem.PKBKGFGNFBL(AODAJENKGLL.Love, jGAMHBIMEAL4, FPFOLIDNJCA, 0);
			MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals47.slotItem.NMMIKDALPMB.gameObject).onClick = (GameObject o) =>
			{
				bool flag = CS_0024_003C_003E8__locals47.slotItem.AIBILHGIDKH != CS_0024_003C_003E8__locals47._003C_003E4__this.HMBMDLAOOCK?.AIBILHGIDKH;
				CS_0024_003C_003E8__locals47._003C_003E4__this.BHJDPPFLDPM(CS_0024_003C_003E8__locals47.slotItem, flag, ENDKBHEGJFI: true, flag);
			};
			POAFKPHHJCE.Add(CS_0024_003C_003E8__locals47.slotItem);
		}
		NKHKCGIMGKM.DOOGIMJCHOP(NDLPBGGFIIO.APACANAFENH.LeftStick);
		NKHKCGIMGKM.EPCECPPLHCO(NDLPBGGFIIO.BMIKAFKBLKO.Hover);
		EBPOFLJGDIC.HONLKJDKKON(PJMFIBGJDIJ);
		NKNMKJINDIL();
		ALLCGAMEEAG();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		LPGHBBNLIFA();
		CKICNBEELJP();
	}

	private void OEGHDGIJMJK()
	{
		OEGHDGIJMJK(KLIBKJKCJHE: true);
	}

	[CompilerGenerated]
	private void ILJNGBBPKLH(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE5*/;
	}

	private unsafe void NHGANGHNBGP()
	{
		EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LT, ELNGCLPBOGN.GKEELKNFOKK);
		EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RT, ELNGCLPBOGN.NPBJCOCJJIF);
		EBPOFLJGDIC.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_L3, (HIDInputActionBinding PEGKPGKABMP) =>
		{
			if (LKFGLPFKHPO && ALLDLGDDAPO)
			{
				LCJDDBPEHGD(NMBFAHLNFFF: true);
				BCMPKEJBCBB.DHNDPMHPEJB(HCONJEKJMEA.transform);
				BCMPKEJBCBB.KNLHDKELCAF(HCONJEKJMEA.transform);
				BLBLMNGFKMF();
			}
		});
		BCMPKEJBCBB.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_L3, (HIDInputActionBinding PEGKPGKABMP) =>
		{
			//IL_0007: Invalid comparison between Unknown and I4
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(int*)(nint)/*Error near IL_0004: Stack underflow*/ = (sbyte)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000c: Stack underflow*/ >= -1)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (52u < 7u)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0015: Stack underflow*/>> 6;
			/*Error near IL_0015: Unknown opcode: 0xEF*/;
		});
		BCMPKEJBCBB.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, (HIDInputActionBinding PEGKPGKABMP) =>
		{
			//IL_0007: Invalid comparison between Unknown and I4
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(int*)(nint)/*Error near IL_0004: Stack underflow*/ = (sbyte)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000c: Stack underflow*/ >= -1)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (52u < 7u)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0015: Stack underflow*/>> 6;
			/*Error near IL_0015: Unknown opcode: 0xEF*/;
		});
		BLBLMNGFKMF();
		AIMGDMHHJLH.IBNJIPPNIJI(HFAKLOGEFPC);
		LCJDDBPEHGD(NMBFAHLNFFF: false);
	}

	private void OJGNHMKAIFD()
	{
		for (int i = 0; i < FHDKEHCNBEM.NDHGHLJMJKB; i++)
		{
			FHDKEHCNBEM.GKHIABNLNHG(i);
		}
	}

	private void LPGHBBNLIFA()
	{
		if (OABOBCLPHDI)
		{
			return;
		}
		OABOBCLPHDI = true;
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM is object[] array)
		{
			FPFOLIDNJCA = (uint)array[0];
			if (array.Length >= 2 && (bool)array[1])
			{
				BarrackHelper.JPLAOKPLEJF.DECCGFMOFKA(BKKAJGFFAHG.OverviewToTalentTree);
				MOBMFPEBLLF = (bool)array[1];
			}
			else
			{
				MOBMFPEBLLF = false;
			}
		}
		else
		{
			LACJHPEEBJD lACJHPEEBJD = MMCIMBBDCPD.CEGOMBCLFEM as LACJHPEEBJD;
			FPFOLIDNJCA = (uint)HNPDKPBBNJF.PHIHIGNAELM(lACJHPEEBJD.JOKJKBCBJAG((object)1), -1L);
			if (lACJHPEEBJD.LFBGOBBCKDE >= 2 && HNPDKPBBNJF.HPMPMEAOIDN(lACJHPEEBJD.JOKJKBCBJAG((object)2)))
			{
				BarrackHelper.JPLAOKPLEJF.DECCGFMOFKA(BKKAJGFFAHG.OverviewToTalentTree);
				MOBMFPEBLLF = HNPDKPBBNJF.HPMPMEAOIDN(lACJHPEEBJD.JOKJKBCBJAG((object)2));
			}
			else
			{
				MOBMFPEBLLF = false;
			}
		}
		HNPDKPBBNJF.EJIOKCJNFOL(GNFHEGJOLAO, JLDANEKNAAH: false);
		HNPDKPBBNJF.EJIOKCJNFOL(OHKMBHIGNEL, JLDANEKNAAH: false);
		Singleton<MessageSystemEx>.Instance.AddListener(39000u, DAKAAHGMPKL);
		Singleton<MessageSystemEx>.Instance.AddListener(38001u, MGIDBEGBBDO);
		Singleton<MessageSystemEx>.Instance.AddListener(38002u, NDHGCODHKFI);
		Singleton<MessageSystemEx>.Instance.AddListener(38003u, KGJMOHCKPJE);
		Singleton<MessageSystemEx>.Instance.AddListener(1957u, MEOMEKIEHAO);
		Singleton<MessageSystemEx>.Instance.AddListener(1958u, MEOMEKIEHAO);
		MHCKECCEIAH.DCCGIKDBLPO(EDLAFMDLDCB.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			OEGHDGIJMJK();
		};
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JDCDBANLCCB();
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MCLMDBMMILG();
		};
		MHCKECCEIAH.DCCGIKDBLPO(IJDMJKMIAKL.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xE5*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(PPBBCLODNPM.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xE5*/;
		};
		UICommonContainer component = CJFGBEHPGAK.GetComponent<UICommonContainer>();
		ELNGCLPBOGN = new NKGGOFPEMDB(component.HFMJBAMEBMN().transform, CJFGBEHPGAK);
		MHCKECCEIAH.DCCGIKDBLPO(ELNGCLPBOGN.DHMMAECJJPA.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MGOPHNFALDN(GNNMPHMIFFF: false);
		};
		MHCKECCEIAH.DCCGIKDBLPO(ELNGCLPBOGN.KHOEHFIDBCE.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MGOPHNFALDN();
		};
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, JDCDBANLCCB);
		GJBCPBGGIMI = new GIEGNPNOLHM(DIFDOJCCIPN.GetComponent<UIContainer>().BAELAHFIHKD().transform);
		LMBGJOCKGBF = new GIEGNPNOLHM(KIEAENCEMAE.GetComponent<UIContainer>().BAELAHFIHKD().transform);
		GJBCPBGGIMI.LNOLELKHBPE(GDDCPFPALBI);
		LMBGJOCKGBF.LNOLELKHBPE(GDDCPFPALBI);
		HIJEJFLAHFO = new HIGPONMAJIA(FALPOOIHGPA.GetComponent<UIContainer>().BAELAHFIHKD().transform);
		GBPEFMJDKHG = new HIGPONMAJIA(AKINEKMDNKM.GetComponent<UIContainer>().BAELAHFIHKD().transform);
		HIJEJFLAHFO.LNOLELKHBPE(BBNPMLJMIIM);
		GBPEFMJDKHG.LNOLELKHBPE(BBNPMLJMIIM);
		UIRedPointWatcher.FNHOIPPPNIL(HIJEJFLAHFO.IBJLGPDJCPN(), "Talentpedia");
		UIRedPointWatcher.FNHOIPPPNIL(GBPEFMJDKHG.IBJLGPDJCPN(), "Talentpedia");
		ButtonEventTriggerListener.GMBACJEEACH(IFENNPCHPLH).onClick = (GameObject BPHHALPPCME) =>
		{
			LFMIBBIFDFM();
		};
		ButtonEventTriggerListener.GMBACJEEACH(MMLPLNAPLKN).onClick = (GameObject BPHHALPPCME) =>
		{
			EPMOJPKICEP();
		};
		ButtonEventTriggerListener.GMBACJEEACH(MHEFLNCCLNO).onClick = (GameObject BPHHALPPCME) =>
		{
			OMBIAKNEGLK();
		};
		HNPDKPBBNJF.EJIOKCJNFOL(IPOLCFJDAMF, JLDANEKNAAH: true);
		HNPDKPBBNJF.EJIOKCJNFOL(FALPOOIHGPA, JLDANEKNAAH: true);
		HNPDKPBBNJF.EJIOKCJNFOL(AKINEKMDNKM, JLDANEKNAAH: true);
		NHGANGHNBGP();
		NKNMKJINDIL();
	}

	[CompilerGenerated]
	private void EDCDHIOAGFN(GameObject PJIBLJBPEAO)
	{
		MGOPHNFALDN();
	}

	private void PEAOJLMLKAP()
	{
		EMGHKJGHGNK?.Kill();
		EMGHKJGHGNK = null;
	}

	private void IJGPFBPGCGD()
	{
		if (JNGPLDNNDKN != null)
		{
			JNGPLDNNDKN.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		if (BHOEBGGMMPJ != null)
		{
			BHOEBGGMMPJ.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		Transform transform = PCIDMFNEHIK.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		List<uint> list = Singleton<IPOOJMGOLIE>.Instance.JADHMHFDPGL(FPFOLIDNJCA);
		List<PBABGDFGAPJ> list2 = Singleton<IPOOJMGOLIE>.Instance.PIGNCDBJNBB(FPFOLIDNJCA);
		bool flag = list2 != null && list2.Count > 0;
		LMECEJCMHGC hMBMDLAOOCK = HMBMDLAOOCK;
		if ((hMBMDLAOOCK == null || hMBMDLAOOCK.AIBILHGIDKH != AODAJENKGLL.Love) && list.get_Item(0) != 0)
		{
			LMECEJCMHGC hMBMDLAOOCK2 = HMBMDLAOOCK;
			if ((hMBMDLAOOCK2 != null && hMBMDLAOOCK2.AIBILHGIDKH == AODAJENKGLL.Sp && !flag) || !Singleton<IPOOJMGOLIE>.Instance.BHGAAELCDKD(list.get_Item(0)))
			{
				if (JNGPLDNNDKN == null)
				{
					JNGPLDNNDKN = new OCMLLMPANHL(PCIDMFNEHIK.GHHMGPGKEBD(), () =>
					{
						if (HMBMDLAOOCK != null)
						{
							DBEHHLLLHLN.JPPLFBJKJMN = (int)HMBMDLAOOCK.AIBILHGIDKH;
						}
						Singleton<MessageSystemEx>.Instance.SendMessage(29024u, LLODOHKONNJ.NHKPCEKHMKG, new object[2]
						{
							PJOKPBJCEIJ.NEKNMNMDMGF.UIChrTalentPanel,
							true
						});
						Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGunTalentAssemblyPanel);
					});
					JNGPLDNNDKN.OGGCIBGBFGL(HOMJKCMHFCE.OEFJKLGKDEC(180104));
					JNGPLDNNDKN.BNIPLCDAOHK(!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.SquadTalent));
				}
				JNGPLDNNDKN.AGHHMENBCAK(IDJOLHPECMD: true);
				num++;
			}
		}
		LMECEJCMHGC hMBMDLAOOCK3 = HMBMDLAOOCK;
		if (hMBMDLAOOCK3 != null && hMBMDLAOOCK3.AIBILHGIDKH == AODAJENKGLL.Love && list.get_Item(1) != 0 && !Singleton<IPOOJMGOLIE>.Instance.BHGAAELCDKD(list.get_Item(1)))
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(list.get_Item(1));
			int num2 = Singleton<IPOOJMGOLIE>.Instance.BJHLNCDLDHL(list.get_Item(1));
			EBGLLDNOAOO dataById2 = LKPKEOCIFAI.HGAJPGMJEGH.GetDataById(num2);
			uint.TryParse(dataById2?.EAHFEBDIEJH, out var result);
			JIPGEIIMFKB dataById3 = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(result, ignoreEmpty: true);
			uint result2 = 0u;
			bool flag2 = false;
			if ((dataById3?.MEEEPLDGHBJ ?? 0) == 1310 && uint.TryParse(dataById3?.FJOHFBDLKDH ?? "", out result2))
			{
				flag2 = Singleton<JPNCPBHPNLA>.Instance.DNGCDPOAHFN(result2) != result2;
			}
			DLCGAOGPOJO bLBAOLKJKLI = new DLCGAOGPOJO(HOMJKCMHFCE.OEFJKLGKDEC(180105), dataById2.PAPJDGEPNMB, dataById2, dataById, null);
			if (BHOEBGGMMPJ == null)
			{
				BHOEBGGMMPJ = new NPKBCGIDHLG(PCIDMFNEHIK.GHHMGPGKEBD());
			}
			BHOEBGGMMPJ.PKBKGFGNFBL(bLBAOLKJKLI, IOACOOONPAD: true);
			if (flag2)
			{
				BHOEBGGMMPJ.MOBOAFFKKIN(new Dictionary<uint, uint> { { 1u, 1u } });
			}
			BHOEBGGMMPJ.AGHHMENBCAK(IDJOLHPECMD: true);
			BHOEBGGMMPJ.NHGANGHNBGP();
			num++;
		}
		LKFGLPFKHPO = num > 0;
		HNPDKPBBNJF.EJIOKCJNFOL(JGIFNDFNILA, LKFGLPFKHPO);
	}

	private void IBMFAMPNNBJ(bool KLIBKJKCJHE = true)
	{
		HNPDKPBBNJF.EJIOKCJNFOL(OMBLGEKENFA, JLDANEKNAAH: false);
		HNPDKPBBNJF.EJIOKCJNFOL(EOEFCKDNDBN, JLDANEKNAAH: false);
		HNPDKPBBNJF.EJIOKCJNFOL(KNLDCCFGPJA, JLDANEKNAAH: false);
		HNPDKPBBNJF.EJIOKCJNFOL(GNFHEGJOLAO, JLDANEKNAAH: true);
		EAFDDPFKCIO(IKNBKDJPBMC: true);
		if (KLIBKJKCJHE)
		{
			EOBHELMIIEL.SetTrigger("Set2");
		}
		ALLDLGDDAPO = true;
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, OEGHDGIJMJK);
		NKHKCGIMGKM?.DOOGIMJCHOP(NDLPBGGFIIO.APACANAFENH.RightStick);
		NKHKCGIMGKM?.EPCECPPLHCO(NDLPBGGFIIO.BMIKAFKBLKO.Click);
		EBPOFLJGDIC.DHNDPMHPEJB(PJMFIBGJDIJ);
		EBPOFLJGDIC.IJHDOHIDJAF(MLLNNPOCEDM.transform);
		EBPOFLJGDIC.LOBPLAJMABN(MLLNNPOCEDM.transform);
		NKNMKJINDIL();
	}

	private void LPFBFCOJIBD()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && NCLIFGJMABN.HMPIAHGAOHN())
		{
			NKHKCGIMGKM?.PJEMKGCDFIG();
		}
	}

	private List<PBABGDFGAPJ> FHHMKBHPDKP(AODAJENKGLL KMGKMBGJOCK)
	{
		EAHJALNEPMC();
		return KMGKMBGJOCK switch
		{
			AODAJENKGLL.Private => GFMDHNOGLNH, 
			AODAJENKGLL.Public => MHBLFDOGIEF, 
			AODAJENKGLL.Sp => HDJGJEHBCOB, 
			AODAJENKGLL.Love => PJOILBIOHLA, 
			_ => new List<PBABGDFGAPJ>(), 
		};
	}

	protected override float GOHGCLHMAKJ()
	{
		if (BFFLFHOOIEF)
		{
			return 0f;
		}
		return 0.01f;
	}

	private void NIMJMKKMFDJ()
	{
		foreach (LMECEJCMHGC item in LDOCHNPEMLN)
		{
			item.DGGINIALLPJ(ALLDLGDDAPO, HMBMDLAOOCK.AIBILHGIDKH);
			item.OOBMAFNFHCM();
		}
		foreach (LMECEJCMHGC item2 in OHPICNPKFKP)
		{
			item2.DGGINIALLPJ(ALLDLGDDAPO, HMBMDLAOOCK.AIBILHGIDKH);
			item2.OOBMAFNFHCM();
		}
		foreach (LMECEJCMHGC item3 in NMPKJMKEANL)
		{
			item3.DGGINIALLPJ(ALLDLGDDAPO, HMBMDLAOOCK.AIBILHGIDKH);
			item3.OOBMAFNFHCM();
		}
		foreach (LMECEJCMHGC item4 in POAFKPHHJCE)
		{
			item4.DGGINIALLPJ(ALLDLGDDAPO, HMBMDLAOOCK.AIBILHGIDKH);
			item4.OOBMAFNFHCM();
		}
	}

	private void FJPHNNNIBCJ(uint DJNFPLOFLIE)
	{
		foreach (NJHEFILLPKA item2 in GPHCAEMIOJJ)
		{
			item2.FCHGPGONDMM(KGLHBNLBMMA: false);
		}
		int num = HNPDKPBBNJF.PKJPHFKJKFG(DevelopProperty.None);
		int num2 = HNPDKPBBNJF.PKJPHFKJKFG(DevelopProperty.AllEnd);
		int num3 = 1;
		Transform transform = JKGDHKAEBEM.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(transform.GetChild(i), JLDANEKNAAH: false);
		}
		for (int j = num; j <= num2 - 1; j++)
		{
			DevelopProperty developProperty = (DevelopProperty)j;
			if (developProperty == DevelopProperty.None)
			{
				continue;
			}
			int num4 = DHCBOKOAOOE.DBCGCFFKLEO(DJNFPLOFLIE, developProperty);
			if (num4 <= 0)
			{
				continue;
			}
			DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(developProperty.ToString());
			if (dOJMNCEFIOO != null)
			{
				string lOFOELMBDBM = dOJMNCEFIOO.JCKKEMPFJOB.EFBNCCHMFCE;
				double num5 = num4;
				string iMBDBDFDNLH = "";
				if (dOJMNCEFIOO.LHDBHFGNLEJ == 2)
				{
					num5 /= 10.0;
					iMBDBDFDNLH = math.floor(num5 * 10.0 + 0.5) / 10.0 + "%";
				}
				Transform transform2 = null;
				transform2 = ((transform.childCount <= num3) ? JKGDHKAEBEM.GHHMGPGKEBD() : transform.GetChild(num3));
				if (num3 > GPHCAEMIOJJ.Count)
				{
					NJHEFILLPKA item = KOLBIFDJLJC(transform2);
					HNPDKPBBNJF.EJIOKCJNFOL(transform2, JLDANEKNAAH: true);
					GPHCAEMIOJJ.Add(item);
				}
				NJHEFILLPKA nJHEFILLPKA = GPHCAEMIOJJ.get_Item(num3 - 1);
				nJHEFILLPKA.FJCKNDEFDKB(lOFOELMBDBM, iMBDBDFDNLH);
				nJHEFILLPKA.FCHGPGONDMM(KGLHBNLBMMA: true);
				num3++;
			}
		}
		HNPDKPBBNJF.EJIOKCJNFOL(transform, num3 > 1);
		DJHKBICPDNA();
	}

	private void DAKAAHGMPKL(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		if ((IHIJNGMLPPK.PGLIFEADPLM as BPDMDDCDCFE).OMPKIALFHKL == FPFOLIDNJCA)
		{
			List<PBABGDFGAPJ> list = Singleton<IPOOJMGOLIE>.Instance.FBGJHMAOIOL(FPFOLIDNJCA);
			for (int i = 0; i <= list.Count - 1; i++)
			{
				PBABGDFGAPJ jGAMHBIMEAL = list.get_Item(i);
				LDOCHNPEMLN.get_Item(i).PKBKGFGNFBL(AODAJENKGLL.Private, jGAMHBIMEAL, FPFOLIDNJCA, i);
			}
			List<PBABGDFGAPJ> list2 = Singleton<IPOOJMGOLIE>.Instance.KMPCDHOCGAN(FPFOLIDNJCA);
			if (list2.Count > 0 && NMPKJMKEANL.Count > 0)
			{
				for (int j = 0; j <= list2.Count - 1; j++)
				{
					PBABGDFGAPJ jGAMHBIMEAL2 = list2.get_Item(j);
					NMPKJMKEANL.get_Item(j).PKBKGFGNFBL(AODAJENKGLL.Sp, jGAMHBIMEAL2, FPFOLIDNJCA, j);
				}
			}
		}
		KPGHNELCAIH(null);
		EAHJALNEPMC();
		BHJDPPFLDPM(HMBMDLAOOCK, FKAKNGIELCK: false, ENDKBHEGJFI: false);
		OJGNHMKAIFD();
	}

	private void IGJFABFCLKG(uint GLMHFKJLMDP)
	{
		foreach (LMECEJCMHGC item in LDOCHNPEMLN)
		{
			item.MHEEICBDOEE();
		}
		foreach (LMECEJCMHGC item2 in OHPICNPKFKP)
		{
			item2.MHEEICBDOEE();
		}
		foreach (LMECEJCMHGC item3 in NMPKJMKEANL)
		{
			item3.MHEEICBDOEE();
		}
		foreach (LMECEJCMHGC item4 in POAFKPHHJCE)
		{
			item4.MHEEICBDOEE();
		}
		if (KOCCAFPIGEO != null)
		{
			KOCCAFPIGEO.MHEEICBDOEE();
		}
		FPFOLIDNJCA = GLMHFKJLMDP;
		HMBMDLAOOCK = null;
		BMGGKDHEGML = null;
		JAHCPALGBHD = null;
		EJHFIAOBMIL = false;
		FDGECOLAGLO = 0uL;
		MNIBCAFFNNI = null;
		JPNMILBAILH.Clear();
		EDBKFLLFFCD.Clear();
		LDOCHNPEMLN.Clear();
		OHPICNPKFKP.Clear();
		NMPKJMKEANL.Clear();
		POAFKPHHJCE.Clear();
		ALLDLGDDAPO = false;
		FKNJOCFOFIK = false;
		CHEADINBPPA = false;
		KOCCAFPIGEO = null;
		HNPDKPBBNJF.EJIOKCJNFOL(GNFHEGJOLAO, JLDANEKNAAH: false);
		HNPDKPBBNJF.EJIOKCJNFOL(OHKMBHIGNEL, JLDANEKNAAH: false);
		PJOKPBJCEIJ.AGLCFCFLHEA();
		NKHKCGIMGKM?.DOOGIMJCHOP(NDLPBGGFIIO.APACANAFENH.LeftStick);
		NKHKCGIMGKM?.EPCECPPLHCO(NDLPBGGFIIO.BMIKAFKBLKO.Hover);
		EBPOFLJGDIC.HONLKJDKKON(PJMFIBGJDIJ);
		NKNMKJINDIL();
		KENHJPCCCJB();
		KKOJEEEEBCL();
		HCLLJPONEBJ();
	}

	private void MGOPHNFALDN(bool GNNMPHMIFFF = true)
	{
		EOBHELMIIEL.SetTrigger("Switch");
		Singleton<MessageSystemEx>.Instance.SendMessage(1954u, this, GNNMPHMIFFF);
		long num = BarrackHelper.JNODPEICECO.AOGLCINKCFP;
		IGJFABFCLKG((uint)num);
		CKICNBEELJP();
	}

	private void KPGHNELCAIH(HJLJHLLOCCF JLMKEKKGPFB, bool JKAHPKHMIFO = false)
	{
		if (JLMKEKKGPFB == null)
		{
			BMGGKDHEGML = null;
			JAHCPALGBHD = null;
			FDGECOLAGLO = 0uL;
			HNPDKPBBNJF.EJIOKCJNFOL(OHKMBHIGNEL, JLDANEKNAAH: false);
			IDKBFFLKBBH(FEOOMPCBKJL.None);
			GJOGIDIJDIE();
			HNPDKPBBNJF.EJIOKCJNFOL(IFENNPCHPLH, JLDANEKNAAH: false);
		}
		else if (EJHFIAOBMIL || JKAHPKHMIFO)
		{
			if (JKAHPKHMIFO)
			{
				EJHFIAOBMIL = true;
			}
			if (BMGGKDHEGML != null)
			{
				BMGGKDHEGML.NKKEJDKGIKJ(BLMAOJBOADE: false);
			}
			BMGGKDHEGML = JLMKEKKGPFB;
			JAHCPALGBHD = JLMKEKKGPFB.EANMONEKEFL;
			if (HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Private || HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Sp)
			{
				FDGECOLAGLO = JAHCPALGBHD.KOKKEMABOMA;
			}
			else if (HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Public || HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Love)
			{
				FDGECOLAGLO = JAHCPALGBHD.HMGLJLNFOOC;
			}
			BMGGKDHEGML.NKKEJDKGIKJ(BLMAOJBOADE: true);
			HNPDKPBBNJF.EJIOKCJNFOL(OHKMBHIGNEL, JLDANEKNAAH: true);
			NNBAGBCPKNA(JAHCPALGBHD);
			NIMJMKKMFDJ();
			GJOGIDIJDIE();
			if (HMBMDLAOOCK.AIBILHGIDKH == AODAJENKGLL.Public)
			{
				bool jLDANEKNAAH = Singleton<IPOOJMGOLIE>.Instance.HGNBFHHECCK(JAHCPALGBHD.KOKKEMABOMA);
				HNPDKPBBNJF.EJIOKCJNFOL(IFENNPCHPLH, jLDANEKNAAH);
			}
			else
			{
				HNPDKPBBNJF.EJIOKCJNFOL(IFENNPCHPLH, JLDANEKNAAH: false);
			}
			NPNNLOHLEAD();
			uint num = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(JAHCPALGBHD?.KOKKEMABOMA ?? 0, ignoreEmpty: true)?.HCMNDPOFEKL ?? 0;
			if (HOLPOMKHNGE == null)
			{
				HOLPOMKHNGE = new FJGJIFGGIGD(HDONMDBEDGE.GHHMGPGKEBD(), FPFOLIDNJCA, num);
				HOLPOMKHNGE.HKDDEMNHEKJ(this);
				HOLPOMKHNGE.KLIIFNHKLDI(NDLPBGGFIIO.AMPBGAJFEGK.LeftStick);
			}
			HOLPOMKHNGE.BIOBNOHBMHF(FPFOLIDNJCA);
			HOLPOMKHNGE.JNOHPAIJMFP(num);
			EBPOFLJGDIC.JDDIIOKDCEM(HGPMGAEKBMA.transform, JLMKEKKGPFB.IIOABMACGMK.transform);
		}
	}

	private void EAHJALNEPMC(List<PBABGDFGAPJ>[] HOOOEBMAFED = null)
	{
		if (HOOOEBMAFED == null)
		{
			HOOOEBMAFED = new List<PBABGDFGAPJ>[8]
			{
				GFMDHNOGLNH,
				MHBLFDOGIEF,
				HDJGJEHBCOB,
				PJOILBIOHLA,
				JPNMILBAILH,
				KOCCAFPIGEO?.KBBGAIFLCLP(),
				KOCCAFPIGEO?.EPIJJFKPEFF(),
				KOCCAFPIGEO?.JBADOKAIDGJ()
			};
		}
		List<PBABGDFGAPJ> list = Singleton<IPOOJMGOLIE>.Instance.HCPMLIJNLKP(FPFOLIDNJCA);
		List<PBABGDFGAPJ> list2 = Singleton<IPOOJMGOLIE>.Instance.ECKJJADAGKG(FPFOLIDNJCA);
		List<PBABGDFGAPJ> list3 = Singleton<IPOOJMGOLIE>.Instance.PIGNCDBJNBB(FPFOLIDNJCA);
		List<PBABGDFGAPJ> list4 = Singleton<IPOOJMGOLIE>.Instance.POFAKEJPDJN(FPFOLIDNJCA);
		Dictionary<uint, PBABGDFGAPJ> dictionary = new Dictionary<uint, PBABGDFGAPJ>();
		Dictionary<ulong, PBABGDFGAPJ> dictionary2 = new Dictionary<ulong, PBABGDFGAPJ>();
		Dictionary<uint, PBABGDFGAPJ> dictionary3 = new Dictionary<uint, PBABGDFGAPJ>();
		Dictionary<ulong, PBABGDFGAPJ> dictionary4 = new Dictionary<ulong, PBABGDFGAPJ>();
		foreach (PBABGDFGAPJ item in list)
		{
			dictionary.set_Item(item.KOKKEMABOMA, item);
		}
		foreach (PBABGDFGAPJ item2 in list3)
		{
			dictionary3.set_Item(item2.KOKKEMABOMA, item2);
		}
		foreach (PBABGDFGAPJ item3 in list2)
		{
			dictionary2.set_Item(item3.HMGLJLNFOOC, item3);
		}
		foreach (PBABGDFGAPJ item4 in list4)
		{
			dictionary4.set_Item(item4.HMGLJLNFOOC, item4);
		}
		List<PBABGDFGAPJ>[] array = HOOOEBMAFED;
		foreach (List<PBABGDFGAPJ> list5 in array)
		{
			if (list5 == null)
			{
				continue;
			}
			for (int j = 0; j < list5.Count; j++)
			{
				PBABGDFGAPJ pBABGDFGAPJ = list5.get_Item(j);
				switch ((JALGLMNONBI)pBABGDFGAPJ.GBPEAPADEMG.KJIHEGPIOPH)
				{
				case JALGLMNONBI.Private:
					if (dictionary.ContainsKey(pBABGDFGAPJ.KOKKEMABOMA))
					{
						list5.set_Item(j, dictionary.get_Item(pBABGDFGAPJ.KOKKEMABOMA));
					}
					break;
				case JALGLMNONBI.Sp:
					if (dictionary3.ContainsKey(pBABGDFGAPJ.KOKKEMABOMA))
					{
						list5.set_Item(j, dictionary3.get_Item(pBABGDFGAPJ.KOKKEMABOMA));
					}
					break;
				case JALGLMNONBI.Public:
					if (dictionary2.ContainsKey(pBABGDFGAPJ.HMGLJLNFOOC))
					{
						list5.set_Item(j, dictionary2.get_Item(pBABGDFGAPJ.HMGLJLNFOOC));
					}
					break;
				case JALGLMNONBI.Love:
					if (dictionary4.ContainsKey(pBABGDFGAPJ.HMGLJLNFOOC))
					{
						list5.set_Item(j, dictionary4.get_Item(pBABGDFGAPJ.HMGLJLNFOOC));
					}
					break;
				}
			}
		}
	}

	[CompilerGenerated]
	private void IGLIEKDJLJP()
	{
		BMGGKDHEGML = null;
		MNIBCAFFNNI = null;
	}

	private void FIPHELGEJOM()
	{
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(393020));
	}

	private void NNBAGBCPKNA(PBABGDFGAPJ EANMONEKEFL)
	{
		uint lHGKAOAFCJL = EANMONEKEFL.KOKKEMABOMA;
		NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(EANMONEKEFL.KOKKEMABOMA);
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(EANMONEKEFL.KOKKEMABOMA);
		PAHGIFJBDIM.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
		LHNEGEECNLH.text = dataById?.HMBHHBPCHIP?.EFBNCCHMFCE ?? "";
		MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById2.IILPPJKCLIO);
		JJJFDMEIEAG(EANMONEKEFL);
		HNPDKPBBNJF.EJIOKCJNFOL(MJFBGAPPMIF, JLDANEKNAAH: false);
		HNPDKPBBNJF.EJIOKCJNFOL(JNBGEOGAOAE, JLDANEKNAAH: false);
		if (Singleton<IPOOJMGOLIE>.Instance.KDCDMMDJDBH(lHGKAOAFCJL))
		{
			HNPDKPBBNJF.EJIOKCJNFOL(JNBGEOGAOAE, JLDANEKNAAH: true);
			uint num = Singleton<IPOOJMGOLIE>.Instance.PMEOIOFIBKD(lHGKAOAFCJL);
			int num2 = 0;
			for (uint num3 = 1u; num3 <= num; num3++)
			{
				BNJNAAKCNJE bNJNAAKCNJE;
				if (num2 >= EBMMJDCGDKA.Count)
				{
					bNJNAAKCNJE = new BNJNAAKCNJE(PJAJKNBKOGJ.GHHMGPGKEBD());
					EBMMJDCGDKA.Add(bNJNAAKCNJE);
				}
				else
				{
					bNJNAAKCNJE = EBMMJDCGDKA.get_Item(num2);
				}
				bNJNAAKCNJE.ABAGOKIGIEJ(FPFOLIDNJCA, num3, lHGKAOAFCJL);
				bNJNAAKCNJE.FJCKNDEFDKB();
				bNJNAAKCNJE.OHLMOAKAMBG(num3 == num);
				num2++;
			}
			for (int i = num2; i < EBMMJDCGDKA.Count; i++)
			{
				EBMMJDCGDKA.get_Item(i).BNMIMODLHDJ();
			}
		}
		else
		{
			HNPDKPBBNJF.EJIOKCJNFOL(EAMAENAGFLD, JLDANEKNAAH: false);
			if (LKPKEOCIFAI.LIHJCAMGELB.GetDataById(dataById.OOOMLDFDAFD, ignoreEmpty: true) != null)
			{
				string text = DDMOCHKDFJL(EANMONEKEFL.KOKKEMABOMA);
				MJFBGAPPMIF.text = text;
				HNPDKPBBNJF.EJIOKCJNFOL(MJFBGAPPMIF, JLDANEKNAAH: true);
			}
		}
		IJDNAALKBEE.text = dataById2.HPIFBBHAPHL.EFBNCCHMFCE;
		HNPDKPBBNJF.EJIOKCJNFOL(EAMAENAGFLD, JLDANEKNAAH: false);
		HNPDKPBBNJF.EJIOKCJNFOL(BFOOKOHMLPL, JLDANEKNAAH: false);
		if (Singleton<IPOOJMGOLIE>.Instance.LEDINLBANEB(EANMONEKEFL.HMGLJLNFOOC))
		{
			HNPDKPBBNJF.EJIOKCJNFOL(EAMAENAGFLD, JLDANEKNAAH: true);
			MEKAHLFFJLN(EANMONEKEFL, JGDLOMPJKBM: true);
		}
		else if (dataById.KJIHEGPIOPH == 4)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(EAMAENAGFLD, JLDANEKNAAH: true);
			NHIMDAIFCCM(EANMONEKEFL);
		}
		else
		{
			HNPDKPBBNJF.EJIOKCJNFOL(EAMAENAGFLD, JLDANEKNAAH: true);
			MEKAHLFFJLN(EANMONEKEFL);
		}
		HJJLBPDOKIP(lHGKAOAFCJL);
		LLBCPDMAFPN(EANMONEKEFL);
	}

	private void HFIHLEHPNCG(PBABGDFGAPJ DMLAAAJAFLL)
	{
		DKEGGHPKBJB CS_0024_003C_003E8__locals20 = new DKEGGHPKBJB();
		CS_0024_003C_003E8__locals20._003C_003E4__this = this;
		CS_0024_003C_003E8__locals20.data = DMLAAAJAFLL;
		CS_0024_003C_003E8__locals20.found = false;
		CS_0024_003C_003E8__locals20.loveTalentSlotId = 0u;
		if (CS_0024_003C_003E8__locals20.data.EINHMLNLKGM != 0)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(CS_0024_003C_003E8__locals20.data.EINHMLNLKGM);
			uint num = 0u;
			foreach (ulong item in eOICOPLMKAL.DHANAGEHHOM.MICIAEFKDCO)
			{
				if (item == CS_0024_003C_003E8__locals20.data.HMGLJLNFOOC)
				{
					CS_0024_003C_003E8__locals20.loveTalentSlotId = num;
					CS_0024_003C_003E8__locals20.found = true;
					break;
				}
				num++;
			}
		}
		BOPDJOBFFFE(CS_0024_003C_003E8__locals20.data, () =>
		{
			if (CS_0024_003C_003E8__locals20.found)
			{
				CS_0024_003C_003E8__locals20._003C_003E4__this.IAFBCFMKDBO(AODAJENKGLL.Public, CS_0024_003C_003E8__locals20.loveTalentSlotId, CS_0024_003C_003E8__locals20.data.EINHMLNLKGM, 0u, () =>
				{
					CS_0024_003C_003E8__locals20._003C_003E4__this.MJLCLMHLCJE(AODAJENKGLL.Love, (uint)CS_0024_003C_003E8__locals20._003C_003E4__this.HMBMDLAOOCK.CBJNDIILHBB, CS_0024_003C_003E8__locals20.data.HMGLJLNFOOC, () =>
					{
						PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(180014));
					});
				});
			}
			else
			{
				CS_0024_003C_003E8__locals20._003C_003E4__this.MJLCLMHLCJE(AODAJENKGLL.Love, (uint)CS_0024_003C_003E8__locals20._003C_003E4__this.HMBMDLAOOCK.CBJNDIILHBB, CS_0024_003C_003E8__locals20.data.HMGLJLNFOOC, () =>
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(180014));
				});
			}
		});
	}
}
