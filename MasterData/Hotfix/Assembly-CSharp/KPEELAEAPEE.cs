using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Darkov.Common;
using UnityEngine;

internal sealed class KPEELAEAPEE : IDisposable
{
	[CompilerGenerated]
	private sealed class CPODIPCCGBC
	{
		public uint id;

		public CPODIPCCGBC()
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

		internal bool CABEJJAPBLJ(MHFIKIPKGJJ q)
		{
			return q.BJJDGJBHGNC == id;
		}
	}

	[CompilerGenerated]
	private sealed class PKCAKBBADMC : IEnumerable<GDFEHAAFFIP>, IEnumerable, IEnumerator<GDFEHAAFFIP>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private GDFEHAAFFIP _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public KPEELAEAPEE _003C_003E4__this;

		private HashSet<uint> _003Cseen_003E5__2;

		private List<GDFEHAAFFIP>.Enumerator _003C_003E7__wrap2;

		private Dictionary<uint, List<FFBBIJDNCNP>>.KeyCollection.Enumerator _003C_003E7__wrap3;

		GDFEHAAFFIP IEnumerator<GDFEHAAFFIP>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEA*/;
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
				/*Error near IL_0002: Unknown opcode: 0xEA*/;
			}
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GDFEHAAFFIP>)this).GetEnumerator();
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			switch (_003C_003E1__state)
			{
			case -3:
			case 1:
				try
				{
					break;
				}
				finally
				{
					CFLOAMBEKHM();
				}
			case -4:
			case 2:
				try
				{
					break;
				}
				finally
				{
					LPPHLEGPGFA();
				}
			case -2:
			case -1:
			case 0:
				break;
			}
		}

		[DebuggerHidden]
		IEnumerator<GDFEHAAFFIP> IEnumerable<GDFEHAAFFIP>.GetEnumerator()
		{
			PKCAKBBADMC result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new PKCAKBBADMC(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		public PKCAKBBADMC(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				KPEELAEAPEE kPEELAEAPEE = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003Cseen_003E5__2 = new HashSet<uint>();
					_003C_003E7__wrap2 = Singleton<FOPPEEBGHKL>.Instance.DNEILMGMDOH.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0097;
				case 1:
					_003C_003E1__state = -3;
					goto IL_0097;
				case 2:
					{
						_003C_003E1__state = -4;
						break;
					}
					IL_0097:
					while (_003C_003E7__wrap2.MoveNext())
					{
						GDFEHAAFFIP current = _003C_003E7__wrap2.Current;
						if (current != null && _003Cseen_003E5__2.Add(current.BJHIGAPDGBP))
						{
							_003C_003E2__current = current;
							_003C_003E1__state = 1;
							return true;
						}
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap2 = default;
					_003C_003E7__wrap3 = kPEELAEAPEE.CBPGOKJAKKL.Keys.GetEnumerator();
					_003C_003E1__state = -4;
					break;
				}
				while (_003C_003E7__wrap3.MoveNext())
				{
					CPODIPCCGBC CS_0024_003C_003E8__locals13 = new CPODIPCCGBC();
					CS_0024_003C_003E8__locals13.id = _003C_003E7__wrap3.Current;
					if (!_003Cseen_003E5__2.Add(CS_0024_003C_003E8__locals13.id))
					{
						continue;
					}
					HADMJIALLOH dataById = LKPKEOCIFAI.KJPEADEJLAH.GetDataById(CS_0024_003C_003E8__locals13.id, ignoreEmpty: true);
					if (dataById == null)
					{
						kPEELAEAPEE.NHADPLDNKPF("weapon-quest:" + CS_0024_003C_003E8__locals13.id, "名枪关联任务配置缺失 " + CS_0024_003C_003E8__locals13.id);
						continue;
					}
					bool flag = Singleton<FOPPEEBGHKL>.Instance.KOABBIJMCAC.Exists((MHFIKIPKGJJ q) => q.BJJDGJBHGNC == CS_0024_003C_003E8__locals13.id);
					bool flag2 = Singleton<FOPPEEBGHKL>.Instance.ONFNJBPPOMK(CS_0024_003C_003E8__locals13.id);
					if (!flag && !flag2 && dataById.MLBONCLPFGJ != 1)
					{
						continue;
					}
					GDFEHAAFFIP value = null;
					try
					{
						if (!kPEELAEAPEE.JFDOAIOGIDH.TryGetValue(CS_0024_003C_003E8__locals13.id, out value))
						{
							kPEELAEAPEE.JFDOAIOGIDH.Add(CS_0024_003C_003E8__locals13.id, value = new GDFEHAAFFIP(CS_0024_003C_003E8__locals13.id));
						}
						else if ((flag | flag2) || value.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.InProgress || value.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.ReadyToSubmit || (value.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.NotAcceptable && EHCLKENMEKE(dataById)))
						{
							value.JLECCHDJNKL();
						}
					}
					catch (Exception ex)
					{
						kPEELAEAPEE.NHADPLDNKPF("weapon-data:" + CS_0024_003C_003E8__locals13.id, $"名枪关联任务数据不完整 {CS_0024_003C_003E8__locals13.id}: {ex.Message}");
						kPEELAEAPEE.JFDOAIOGIDH.Remove(CS_0024_003C_003E8__locals13.id);
						value = null;
					}
					if (value == null)
					{
						continue;
					}
					_003C_003E2__current = value;
					_003C_003E1__state = 2;
					return true;
				}
				LPPHLEGPGFA();
				_003C_003E7__wrap3 = default;
				return false;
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

		private void LPPHLEGPGFA()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap3/*cast due to constrained. prefix*/).Dispose();
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap2/*cast due to constrained. prefix*/).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class BLHMHJEBKDA : IEnumerable<HGMFEIEDOKA>, IEnumerable, IEnumerator<HGMFEIEDOKA>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private HGMFEIEDOKA _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private GDFEHAAFFIP quest;

		public GDFEHAAFFIP _003C_003E3__quest;

		private bool _003CinitialRequiredFinished_003E5__2;

		private int _003CfirstIncompleteGroup_003E5__3;

		private List<HGMFEIEDOKA>.Enumerator _003C_003E7__wrap3;

		HGMFEIEDOKA IEnumerator<HGMFEIEDOKA>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (ushort)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: starg 55 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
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
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (ushort)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: starg 55 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		private bool MoveNext()
		{
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003CinitialRequiredFinished_003E5__2 = true;
					_003C_003E7__wrap3 = quest.LJAGHNDEDCH.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_009b;
				case 1:
					_003C_003E1__state = -3;
					goto IL_009b;
				case 2:
					{
						_003C_003E1__state = -4;
						break;
					}
					IL_009b:
					while (_003C_003E7__wrap3.MoveNext())
					{
						HGMFEIEDOKA current = _003C_003E7__wrap3.Current;
						if (current.HNOBDDMAMNP != null)
						{
							if (current.HNOBDDMAMNP.PBIPMMHIDBI == 0 && !current.ANCLLGMIGPE())
							{
								_003CinitialRequiredFinished_003E5__2 = false;
							}
							_003C_003E2__current = current;
							_003C_003E1__state = 1;
							return true;
						}
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap3 = default;
					if (!_003CinitialRequiredFinished_003E5__2)
					{
						return false;
					}
					_003CfirstIncompleteGroup_003E5__3 = int.MaxValue;
					foreach (HGMFEIEDOKA item in quest.BFANOJMOAPK)
					{
						if (!item.ANCLLGMIGPE())
						{
							_003CfirstIncompleteGroup_003E5__3 = Mathf.Min(_003CfirstIncompleteGroup_003E5__3, item.MLCNICPDMMA);
						}
					}
					_003C_003E7__wrap3 = quest.BFANOJMOAPK.GetEnumerator();
					_003C_003E1__state = -4;
					break;
				}
				while (_003C_003E7__wrap3.MoveNext())
				{
					HGMFEIEDOKA current3 = _003C_003E7__wrap3.Current;
					if (current3.MLCNICPDMMA <= _003CfirstIncompleteGroup_003E5__3)
					{
						_003C_003E2__current = current3;
						_003C_003E1__state = 2;
						return true;
					}
				}
				LPPHLEGPGFA();
				_003C_003E7__wrap3 = default;
				return false;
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
		public BLHMHJEBKDA(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			switch (_003C_003E1__state)
			{
			case -3:
			case 1:
				try
				{
					break;
				}
				finally
				{
					CFLOAMBEKHM();
				}
			case -4:
			case 2:
				try
				{
					break;
				}
				finally
				{
					LPPHLEGPGFA();
				}
			case -2:
			case -1:
			case 0:
				break;
			}
		}

		private void CFLOAMBEKHM()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0009: Invalid metadata token*/;
		}

		private void LPPHLEGPGFA()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0009: Invalid metadata token*/;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<HGMFEIEDOKA>)this).GetEnumerator();
		}

		[DebuggerHidden]
		IEnumerator<HGMFEIEDOKA> IEnumerable<HGMFEIEDOKA>.GetEnumerator()
		{
			BLHMHJEBKDA bLHMHJEBKDA;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				bLHMHJEBKDA = this;
			}
			else
			{
				bLHMHJEBKDA = new BLHMHJEBKDA(0);
			}
			bLHMHJEBKDA.quest = _003C_003E3__quest;
			return bLHMHJEBKDA;
		}
	}

	internal const string FLMIHPGFKCJ = "Icon_ESPlayerDetails_Map_Born";

	internal const string MEKKINALIOL = "Icon_ESPlayerDetails_Map_Lost";

	private readonly uint EBGHHMIKNKK;

	private readonly uint OFCCEELDMEP;

	private readonly string LHCNHOIDBPG;

	private readonly DarkovLevelConfigSO JKGCGJEILDL;

	private readonly List<EKBHOIHCBHH> FPNEGNLKCGA = new List<EKBHOIHCBHH>();

	private readonly Dictionary<uint, Vector3> KGAINEKGAIP = new Dictionary<uint, Vector3>();

	private readonly HashSet<string> OKPGOHAKEAL = new HashSet<string>();

	private readonly Dictionary<uint, bool> KJDKCKLJAFB = new Dictionary<uint, bool>();

	private readonly Dictionary<uint, List<FFBBIJDNCNP>> CBPGOKJAKKL = new Dictionary<uint, List<FFBBIJDNCNP>>();

	[CompilerGenerated]
	private readonly PJMHEMDCKDO BHOFAJGBAAC__BackingField = new PJMHEMDCKDO();

	private readonly Dictionary<uint, GDFEHAAFFIP> JFDOAIOGIDH = new Dictionary<uint, GDFEHAAFFIP>();

	public PJMHEMDCKDO AOKHNOKFMIC
	{
		[CompilerGenerated]
		get
		{
			return BHOFAJGBAAC__BackingField;
		}
	}

	private void NCMLMALGCEI()
	{
		LKPKEOCIFAI.GOKEGKGDPKA.ForcePreLoadAll();
		foreach (FFBBIJDNCNP item in LKPKEOCIFAI.GOKEGKGDPKA.GetList())
		{
			if (item != null && item.JBCIIOFOBAC != 0)
			{
				if (!CBPGOKJAKKL.TryGetValue(item.JBCIIOFOBAC, out var value))
				{
					CBPGOKJAKKL.Add(item.JBCIIOFOBAC, value = new List<FFBBIJDNCNP>());
				}
				value.Add(item);
			}
		}
	}

	private void AAJDMAKJHKF()
	{
		HLFHJEOKGDE dataById = LKPKEOCIFAI.DJINGMJOLJH.GetDataById(EBGHHMIKNKK, ignoreEmpty: true);
		if (dataById == null)
		{
			NFAIGNKEFFH.CMHFCBLMKEL($"OutsideConfigMissing stage={EBGHHMIKNKK} reason=StageTableRowMissing");
			return;
		}
		if (JKGCGJEILDL != null)
		{
			AOKHNOKFMIC.OKCKFIKGGLN.AddRange(JKGCGJEILDL.mapNames);
			HashSet<uint> hashSet = new HashSet<uint>();
			foreach (DarkovMapRegionConfig mapRegion in JKGCGJEILDL.mapRegions)
			{
				if (mapRegion != null && mapRegion.regionId != 0 && hashSet.Add(mapRegion.regionId))
				{
					GGEDPNLHCLN(mapRegion);
				}
			}
		}
		if (AOKHNOKFMIC.FHEKCGFFFOA.Count == 0)
		{
			NJMDKMFPOGF nJMDKMFPOGF = LKPKEOCIFAI.NFMPFOPHGIP?.GetDataById(EBGHHMIKNKK, ignoreEmpty: true);
			if (nJMDKMFPOGF == null)
			{
				NFAIGNKEFFH.CMHFCBLMKEL($"OutsideConfigMissing stage={EBGHHMIKNKK} reason=MapStageTableRowMissing");
				return;
			}
			NFAIGNKEFFH.CMHFCBLMKEL($"OutsideConfigFallback stage={EBGHHMIKNKK} reason=NoValidSORegions");
			bool flag = JMAAHFPIFGJ.EFBFFLJACGP(nJMDKMFPOGF.JKDOJMIPCBE, 2, 1f, out var PLDNADKNAIA);
			bool flag2 = JMAAHFPIFGJ.EFBFFLJACGP(nJMDKMFPOGF.DHBPDDJPIEC, 2, 1f, out var PLDNADKNAIA2);
			GGEDPNLHCLN(new DarkovMapRegionConfig
			{
				regionId = 0u,
				displayName = dataById.LOFOELMBDBM?.EFBNCCHMFCE,
				sceneMin = new Vector2(PLDNADKNAIA.x, PLDNADKNAIA.z),
				sceneSize = new Vector2(PLDNADKNAIA2.x, PLDNADKNAIA2.z),
				mapSpritePath = ((flag & flag2) ? nJMDKMFPOGF.MKLKBKDAMOC : string.Empty)
			});
		}
	}

	private void MOKBDICAENE()
	{
		BCNADBCIDCK bCNADBCIDCK = new BCNADBCIDCK(new EFNFHMFKCPJ());
		if (!bCNADBCIDCK.OOBMAFNFHCM(EBGHHMIKNKK, (int)OFCCEELDMEP))
		{
			return;
		}
		HashSet<uint> hashSet = new HashSet<uint>(bCNADBCIDCK.CPBCCELOMJJ.KNHOKDHCILE);
		foreach (uint item in GPADMKLMHLB(hashSet))
		{
			PIIIMEHPPGB dataById = LKPKEOCIFAI.PGFOMEPKMGE.GetDataById(item, ignoreEmpty: true);
			if (dataById == null || dataById.CNIAKPFKFJF != OFCCEELDMEP || (!hashSet.Contains(dataById.FJLPDJOIEAI) && !hashSet.Contains(dataById.DAIHIDLLBGH)))
			{
				continue;
			}
			CMPEJBMILLI dataById2 = LKPKEOCIFAI.JGHEOKGBLBC.GetDataById(dataById.GLIHMAIJMIF, ignoreEmpty: true);
			if (dataById2 != null && dataById2.JDPLBAMGNAN == 4)
			{
				if (!JMAAHFPIFGJ.JDLHMPHBDDD(dataById.OPADFCOKLIM, out var PLDNADKNAIA))
				{
					NHADPLDNKPF("exfil:" + dataById.FJLPDJOIEAI, "撤离点坐标缺失 " + dataById.FJLPDJOIEAI);
				}
				else if (string.IsNullOrWhiteSpace(dataById2.GKGCJCCEELN))
				{
					NHADPLDNKPF("exfil-icon:" + dataById.FJLPDJOIEAI, "撤离点图标缺失 " + dataById.FJLPDJOIEAI);
				}
				else
				{
					FPNEGNLKCGA.Add(GJKHCGKCLKL(0x10000000 | dataById.DAIHIDLLBGH, PLDNADKNAIA, dataById2.GKGCJCCEELN, string.Empty));
				}
			}
		}
		HashSet<uint> hashSet2 = new HashSet<uint>(bCNADBCIDCK.CPBCCELOMJJ.LLGNJONPOHF);
		foreach (uint item2 in GPADMKLMHLB(hashSet2))
		{
			EPDHJBBJMGM dataById3 = LKPKEOCIFAI.LCGBPMMJMMP.GetDataById(item2, ignoreEmpty: true);
			if (dataById3 != null && dataById3.CNIAKPFKFJF == OFCCEELDMEP && (hashSet2.Contains(dataById3.FJLPDJOIEAI) || hashSet2.Contains(dataById3.IHCHOJFOAAJ)))
			{
				if (JMAAHFPIFGJ.JDLHMPHBDDD(dataById3.OPADFCOKLIM, out var PLDNADKNAIA2))
				{
					KGAINEKGAIP.set_Item(dataById3.IHCHOJFOAAJ, PLDNADKNAIA2);
				}
				else
				{
					NHADPLDNKPF("npc:" + dataById3.FJLPDJOIEAI, "NPC 坐标缺失 " + dataById3.FJLPDJOIEAI);
				}
			}
		}
	}

	public void OOBMAFNFHCM()
	{
		foreach (BKGIAHOFACG item in AOKHNOKFMIC.FHEKCGFFFOA)
		{
			item.PCPFALMGEFF = item.DKFNAKMCHAF.regionId == 0 || Singleton<MHJIIPMGNOD>.Instance.ICJANJDHNDM(item.DKFNAKMCHAF.regionId);
			uint regionId = item.DKFNAKMCHAF.regionId;
			if (!KJDKCKLJAFB.TryGetValue(regionId, out var value) || value != item.PCPFALMGEFF)
			{
				NFAIGNKEFFH.CMHFCBLMKEL($"OutsideUnlockState stage={EBGHHMIKNKK} region={regionId} unlocked={item.PCPFALMGEFF} hasMapInfo={item.FFAHJOPCPBL.HINKHPHGKJN} sprite={item.FFAHJOPCPBL.JEJNADDGAPN}");
			}
			KJDKCKLJAFB.set_Item(regionId, item.PCPFALMGEFF);
		}
		AOKHNOKFMIC.CKNPHAENDJK.Clear();
		AOKHNOKFMIC.CKNPHAENDJK.AddRange(FPNEGNLKCGA);
		JBFKHOGOJGM();
	}

	private bool CPKOFHMDJHD(uint JIIPEPEMJPO)
	{
		if (!CBPGOKJAKKL.TryGetValue(JIIPEPEMJPO, out var value))
		{
			return false;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		foreach (FFBBIJDNCNP item in value)
		{
			if (num >= item.GMLFOLFOMEC && num >= item.AONOBFFFPFK && Singleton<FOPPEEBGHKL>.Instance.KFGMBMKHECJ(item.IHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}

	[IteratorStateMachine(typeof(PKCAKBBADMC))]
	private IEnumerable<GDFEHAAFFIP> MGIOLJJILJK()
	{
		//yield-return decompiler failed: Could not find currentField
		return new PKCAKBBADMC(-2)
		{
			_003C_003E4__this = this
		};
	}

	private static string INHFBLHKBEK(GDFEHAAFFIP JBMFNALODFH, bool JFAPFGPBLIB)
	{
		string text;
		if (JFAPFGPBLIB)
		{
			text = "Weapon";
		}
		else
		{
			text = ((JBMFNALODFH.NLCEOGLCJCH == GDFEHAAFFIP.JLADLNFPNMA.MainQuest) ? "Main" : "Side");
		}
		return JBMFNALODFH.BFNMHCFDELN switch
		{
			GDFEHAAFFIP.OALJIMKFGNN.Acceptable => "Icon_ESPlayerDetails_Map_" + text + (JFAPFGPBLIB ? "InProgress" : "Available"), 
			GDFEHAAFFIP.OALJIMKFGNN.InProgress => "Icon_ESPlayerDetails_Map_" + text + "InProgress", 
			GDFEHAAFFIP.OALJIMKFGNN.ReadyToSubmit => "Icon_ESPlayerDetails_Map_" + ((text == "Side") ? "SIde" : text) + "Completed", 
			_ => null, 
		};
	}

	private void GGEDPNLHCLN(DarkovMapRegionConfig OFFJPDGKNDL)
	{
		NFAIGNKEFFH.CMHFCBLMKEL(string.Format("OutsideRegion stage={0} region={1} min={2} size={3} displayType={4} sprite={5}", EBGHHMIKNKK, OFFJPDGKNDL.regionId, OFFJPDGKNDL.sceneMin.ToString("F2"), OFFJPDGKNDL.sceneSize.ToString("F2"), OFFJPDGKNDL.displayType, OFFJPDGKNDL.mapSpritePath));
		GOMPKAKEGOL OHOBGIGFMNL = default;
		AFBOOGAAHOB pBKDJDIEMAG = LKPKEOCIFAI.PBKDJDIEMAG;
		ONADOHNODHD.LHDEOFBIING(ref OHOBGIGFMNL, (pBKDJDIEMAG != null) ? ((float)pBKDJDIEMAG.EMOELKOFJHI) : 0f, (pBKDJDIEMAG != null) ? ((float)pBKDJDIEMAG.HGEKOMKLHPE) : 0f);
		if (OFFJPDGKNDL.regionId != 0)
		{
			ONADOHNODHD.GOGHKECJDKA(ref OHOBGIGFMNL, OFFJPDGKNDL);
		}
		string text = OAPJEDFGEFL.OBBMPDCADGJ(OFFJPDGKNDL.mapSpritePath);
		AOKHNOKFMIC.FHEKCGFFFOA.Add(new BKGIAHOFACG
		{
			DKFNAKMCHAF = OFFJPDGKNDL,
			FFAHJOPCPBL = new GOMPKAKEGOL
			{
				JMDOGCNAFMP = OFFJPDGKNDL.regionId,
				LNCPGHKBIDB = OFFJPDGKNDL.sceneMin,
				IOAHDOMAJCD = OFFJPDGKNDL.sceneSize,
				JEJNADDGAPN = text,
				HINKHPHGKJN = (OFFJPDGKNDL.displayType == HAKPNEIAJMI.Normal && !string.IsNullOrWhiteSpace(text) && OFFJPDGKNDL.sceneSize.x > 0f && OFFJPDGKNDL.sceneSize.y > 0f),
				HILCOLJHMNG = ONADOHNODHD.NLGDLFHLBON(OHOBGIGFMNL),
				DOLOKNHEMDK = ONADOHNODHD.KLHEINMCPMB(OHOBGIGFMNL),
				EDLKPEIPPIG = OHOBGIGFMNL.EDLKPEIPPIG
			}
		});
	}

	public void Dispose()
	{
		if (JKGCGJEILDL != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(JKGCGJEILDL);
		}
	}

	private void NHOKCIPANPL(HashSet<string> HNPPLDMGFGH, string JJHIEGJDPCP, uint IHCHOJFOAAJ, Vector3 OPADFCOKLIM, string HJANMMINPGN, GDFEHAAFFIP JBMFNALODFH)
	{
		if (HNPPLDMGFGH.Add(JJHIEGJDPCP))
		{
			EKBHOIHCBHH item = GJKHCGKCLKL(IHCHOJFOAAJ, OPADFCOKLIM, HJANMMINPGN, JBMFNALODFH.HNOBDDMAMNP.LOFOELMBDBM?.EFBNCCHMFCE ?? string.Empty);
			item.AFCKCGOPEPP = GMKOGKNBNCK.Quest;
			AOKHNOKFMIC.CKNPHAENDJK.Add(item);
		}
	}

	private void JBFKHOGOJGM()
	{
		HashSet<string> hNPPLDMGFGH = new HashSet<string>();
		foreach (GDFEHAAFFIP item in MGIOLJJILJK())
		{
			if (item?.HNOBDDMAMNP == null)
			{
				continue;
			}
			bool flag = CBPGOKJAKKL.ContainsKey(item.BJHIGAPDGBP);
			if ((flag && !CPKOFHMDJHD(item.BJHIGAPDGBP)) || (!flag && item.NLCEOGLCJCH != GDFEHAAFFIP.JLADLNFPNMA.MainQuest && item.NLCEOGLCJCH != GDFEHAAFFIP.JLADLNFPNMA.SideQuest))
			{
				continue;
			}
			string text = INHFBLHKBEK(item, flag);
			if (text == null)
			{
				continue;
			}
			if (item.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.InProgress)
			{
				foreach (HGMFEIEDOKA item2 in MDFIFLPGBID(item))
				{
					AOKOAENIODH hNOBDDMAMNP = item2.HNOBDDMAMNP;
					if (hNOBDDMAMNP != null && hNOBDDMAMNP.AKLDKDNDKIP == EBGHHMIKNKK && !item2.ANCLLGMIGPE())
					{
						if (!JMAAHFPIFGJ.JDLHMPHBDDD(hNOBDDMAMNP.AIKOEBEIHPM, out var PLDNADKNAIA))
						{
							NHADPLDNKPF("quest-target:" + hNOBDDMAMNP.PBCFNHDFBKI, "任务追踪坐标缺失 " + hNOBDDMAMNP.PBCFNHDFBKI);
						}
						else
						{
							NHOKCIPANPL(hNPPLDMGFGH, "target:" + hNOBDDMAMNP.PBCFNHDFBKI, 0x40000000 | hNOBDDMAMNP.PBCFNHDFBKI, PLDNADKNAIA, text, item);
						}
					}
				}
				continue;
			}
			bool flag2 = item.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.Acceptable;
			uint num = (flag2 ? item.HNOBDDMAMNP.MLBONCLPFGJ : item.HNOBDDMAMNP.HHMAEAELOEM);
			uint num2 = (flag2 ? item.HNOBDDMAMNP.AOOPGMPEJHF : item.HNOBDDMAMNP.MHIHDFKKCHA);
			if (num == 1 && num2 != 0)
			{
				if (KGAINEKGAIP.TryGetValue(num2, out var value))
				{
					NHOKCIPANPL(hNPPLDMGFGH, "npc:" + item.BJHIGAPDGBP + ":" + num2, 0x60000000 | item.BJHIGAPDGBP, value, text, item);
				}
				else if (item.HNOBDDMAMNP.JJDBINEHHEK == EBGHHMIKNKK)
				{
					NHADPLDNKPF("quest-npc:" + num2, "任务关联 NPC 不在本关卡配置中 " + num2);
				}
			}
		}
	}

	[IteratorStateMachine(typeof(BLHMHJEBKDA))]
	internal static IEnumerable<HGMFEIEDOKA> MDFIFLPGBID(GDFEHAAFFIP JBMFNALODFH)
	{
		//yield-return decompiler failed: Could not find currentField
		return new BLHMHJEBKDA(-2)
		{
			_003C_003E3__quest = JBMFNALODFH
		};
	}

	private static bool EHCLKENMEKE(HADMJIALLOH KCFPHCCKLHD)
	{
		foreach (uint item in KCFPHCCKLHD.ALDHODIFIEJ)
		{
			if (!Singleton<FOPPEEBGHKL>.Instance.ONFNJBPPOMK(item))
			{
				return false;
			}
		}
		return true;
	}

	public KPEELAEAPEE(uint PAPNJOHELJJ, uint GFBACICECDP)
	{
		EBGHHMIKNKK = PAPNJOHELJJ;
		OFCCEELDMEP = GFBACICECDP;
		LHCNHOIDBPG = FFHMEDHDOCG.GLPMJJNAPLI(PAPNJOHELJJ);
		JKGCGJEILDL = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<DarkovLevelConfigSO>(LHCNHOIDBPG);
		NFAIGNKEFFH.CMHFCBLMKEL($"OutsideConfig stage={EBGHHMIKNKK} worldLevel={OFCCEELDMEP} path={LHCNHOIDBPG} loaded={JKGCGJEILDL != null} regionCount={((JKGCGJEILDL != null) ? (JKGCGJEILDL.mapRegions?.Count ?? 0) : 0)}");
		AAJDMAKJHKF();
		MOKBDICAENE();
		NCMLMALGCEI();
		OOBMAFNFHCM();
	}

	private static EKBHOIHCBHH GJKHCGKCLKL(uint IHCHOJFOAAJ, Vector3 OPADFCOKLIM, string HJANMMINPGN, string LOFOELMBDBM)
	{
		return new EKBHOIHCBHH
		{
			BJHIGAPDGBP = IHCHOJFOAAJ,
			PKGABAEELAA = OPADFCOKLIM,
			MHEOFPKFHEI = OAPJEDFGEFL.OKBKOOIDHFD(HJANMMINPGN),
			HEAKDELLBPK = LOFOELMBDBM,
			IKCBLPCLLLK = "OutsideMap_" + IHCHOJFOAAJ,
			MHDMOKEMAGI = true,
			AFCKCGOPEPP = GMKOGKNBNCK.Interact
		};
	}

	private void NHADPLDNKPF(string JJHIEGJDPCP, string DKMPBDOFJNA)
	{
		OKPGOHAKEAL.Add(JJHIEGJDPCP);
	}

	private HashSet<uint> GPADMKLMHLB(HashSet<uint> OMAPICLAIFM)
	{
		HashSet<uint> hashSet = new HashSet<uint>(OMAPICLAIFM);
		foreach (uint item in OMAPICLAIFM)
		{
			if (item >= 10000000 && item <= 99999999 && OFCCEELDMEP <= 9)
			{
				hashSet.Add(item / 10000 * 100000 + OFCCEELDMEP * 10000 + item % 10000);
			}
		}
		return hashSet;
	}
}
