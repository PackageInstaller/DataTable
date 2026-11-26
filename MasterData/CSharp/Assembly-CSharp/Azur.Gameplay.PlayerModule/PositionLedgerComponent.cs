using System;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

internal sealed class PositionLedgerComponent
{
	private struct LedgerSlot
	{
		public bool isValid;

		public Vector3 position;

		public Quaternion rotation;

		public int frame;

		public float timestamp;
	}

	private readonly LedgerSlot[] m_ledgerSlots = new LedgerSlot[8];

	private static readonly EPosLedgerSource[] s_transferApplyResolveOrder = new EPosLedgerSource[1] { EPosLedgerSource.ClientPostTransfer };

	private static readonly EPosLedgerSource[] s_birthResolveOrder = new EPosLedgerSource[3]
	{
		EPosLedgerSource.ServerSceneBirth,
		EPosLedgerSource.ClientSceneBirth,
		EPosLedgerSource.ServerSync
	};

	private static readonly EPosLedgerSource[] s_mainControlSwitchResolveOrder = new EPosLedgerSource[2]
	{
		EPosLedgerSource.SwitchControl,
		EPosLedgerSource.LiveControlling
	};

	private static readonly EPosLedgerSource[] s_mountContextResolveOrder = new EPosLedgerSource[3]
	{
		EPosLedgerSource.Mount,
		EPosLedgerSource.SwitchControl,
		EPosLedgerSource.LiveControlling
	};

	private static readonly EPosLedgerSource[] s_photoEnterResolveOrder = new EPosLedgerSource[2]
	{
		EPosLedgerSource.Photo,
		EPosLedgerSource.LiveControlling
	};

	private static readonly EPosLedgerSource[] s_liveMapResolveOrder = new EPosLedgerSource[1] { EPosLedgerSource.LiveControlling };

	private static readonly EPosLedgerSource[] s_entityCreateResolveOrder = new EPosLedgerSource[4]
	{
		EPosLedgerSource.LiveControlling,
		EPosLedgerSource.ServerSceneBirth,
		EPosLedgerSource.ClientSceneBirth,
		EPosLedgerSource.ServerSync
	};

	internal void Set(EPosLedgerSource source, Vector3 position, Quaternion rotation)
	{
		int slotIndex = GetSlotIndex(source);
		if (slotIndex >= 0)
		{
			m_ledgerSlots[slotIndex] = new LedgerSlot
			{
				isValid = true,
				position = position,
				rotation = rotation,
				frame = Time.frameCount,
				timestamp = Time.time
			};
			LedgerSlot slot = m_ledgerSlots[slotIndex];
			PositionLedgerTrace.RecordSet(source, CreateSnapshot(source, slot));
		}
	}

	internal void Set(EPosLedgerSource source, Vector3 position)
	{
		Set(source, position, Quaternion.identity);
	}

	internal void Invalidate(EPosLedgerSource sources)
	{
		for (int i = 0; i < m_ledgerSlots.Length; i++)
		{
			EPosLedgerSource ePosLedgerSource = IndexToSource(i);
			if (ePosLedgerSource != EPosLedgerSource.None && (sources & ePosLedgerSource) != 0)
			{
				m_ledgerSlots[i].isValid = false;
			}
		}
		PositionLedgerTrace.RecordInvalidate(sources);
	}

	internal bool TryGet(EPosLedgerSource mask, out PositionSnapshot snapshot)
	{
		return TryGet(mask, EPosLedgerUsage.Unspecified, out snapshot);
	}

	internal bool TryGet(EPosLedgerSource mask, EPosLedgerUsage usage, out PositionSnapshot snapshot)
	{
		snapshot = default;
		if (mask == EPosLedgerSource.None)
		{
			PositionLedgerTrace.RecordTryGet(mask, usage, hit: false, snapshot, "TryGet", "D:\\JenkinsPipeline\\Jenkins_P3_CN_OB1.0-Client-PC-Release_51.139\\Client\\Assets\\Scripts\\Gameplay\\Player\\Module\\PositionManager\\Component\\PositionLedgerComponent.cs", 135);
			return false;
		}
		if (TryGetResolveOrder(mask, out var order))
		{
			foreach (EPosLedgerSource source in order)
			{
				if (TryReadSource(source, out snapshot))
				{
					PositionLedgerTrace.RecordTryGet(mask, usage, hit: true, snapshot, "TryGet", "D:\\JenkinsPipeline\\Jenkins_P3_CN_OB1.0-Client-PC-Release_51.139\\Client\\Assets\\Scripts\\Gameplay\\Player\\Module\\PositionManager\\Component\\PositionLedgerComponent.cs", 149);
					return true;
				}
			}
			PositionLedgerTrace.RecordTryGet(mask, usage, hit: false, snapshot, "TryGet", "D:\\JenkinsPipeline\\Jenkins_P3_CN_OB1.0-Client-PC-Release_51.139\\Client\\Assets\\Scripts\\Gameplay\\Player\\Module\\PositionManager\\Component\\PositionLedgerComponent.cs", 153);
			return false;
		}
		if (IsSingleSource(mask))
		{
			bool flag = TryReadSource(mask, out snapshot);
			PositionLedgerTrace.RecordTryGet(mask, usage, flag, snapshot, "TryGet", "D:\\JenkinsPipeline\\Jenkins_P3_CN_OB1.0-Client-PC-Release_51.139\\Client\\Assets\\Scripts\\Gameplay\\Player\\Module\\PositionManager\\Component\\PositionLedgerComponent.cs", 160);
			return flag;
		}
		PositionLedgerTrace.RecordTryGet(mask, usage, hit: false, snapshot, "TryGet", "D:\\JenkinsPipeline\\Jenkins_P3_CN_OB1.0-Client-PC-Release_51.139\\Client\\Assets\\Scripts\\Gameplay\\Player\\Module\\PositionManager\\Component\\PositionLedgerComponent.cs", 164);
		return false;
	}

	internal bool TryGet(EPosLedgerSource mask, EPosLedgerUsage usage, Action<PositionSnapshot> onHit)
	{
		if (!TryGet(mask, usage, out var snapshot))
		{
			return false;
		}
		onHit?.Invoke(snapshot);
		return true;
	}

	internal bool TryGetLiveControlling(out Vector3 position)
	{
		position = default;
		if (!TryGet(EPosLedgerSource.LiveControlling, out var snapshot))
		{
			return false;
		}
		position = snapshot.position;
		return true;
	}

	internal bool TryGetLiveControlling(out Vector3 position, out Quaternion rotation)
	{
		position = default;
		rotation = Quaternion.identity;
		if (!TryGet(EPosLedgerSource.LiveControlling, out var snapshot))
		{
			return false;
		}
		position = snapshot.position;
		rotation = snapshot.rotation;
		return true;
	}

	internal bool TryGetBirthPosition(out Vector3 position, out Quaternion rotation)
	{
		position = default;
		rotation = Quaternion.identity;
		if (!TryGet(EPosLedgerSource.ServerSync | EPosLedgerSource.ServerSceneBirth | EPosLedgerSource.ClientSceneBirth, out var snapshot))
		{
			return false;
		}
		position = snapshot.position;
		rotation = snapshot.rotation;
		return true;
	}

	internal void Clear()
	{
		for (int i = 0; i < m_ledgerSlots.Length; i++)
		{
			m_ledgerSlots[i].isValid = false;
		}
		PositionLedgerTrace.RecordInvalidate(EPosLedgerSource.Any);
	}

	private bool TryReadSource(EPosLedgerSource source, out PositionSnapshot snapshot)
	{
		snapshot = default;
		int slotIndex = GetSlotIndex(source);
		if (slotIndex < 0 || !m_ledgerSlots[slotIndex].isValid)
		{
			return false;
		}
		snapshot = CreateSnapshot(source, m_ledgerSlots[slotIndex]);
		return true;
	}

	private static PositionSnapshot CreateSnapshot(EPosLedgerSource source, LedgerSlot slot)
	{
		return new PositionSnapshot
		{
			source = source,
			position = slot.position,
			rotation = slot.rotation,
			frame = slot.frame,
			timestamp = slot.timestamp
		};
	}

	private static bool IsSingleSource(EPosLedgerSource mask)
	{
		if (mask > EPosLedgerSource.None)
		{
			return (mask & (mask - 1)) == 0;
		}
		return false;
	}

	private static bool TryGetResolveOrder(EPosLedgerSource mask, out EPosLedgerSource[] order)
	{
		switch (mask)
		{
		case EPosLedgerSource.ClientPostTransfer:
			order = s_transferApplyResolveOrder;
			return true;
		case EPosLedgerSource.ServerSync | EPosLedgerSource.ServerSceneBirth | EPosLedgerSource.ClientSceneBirth:
			order = s_birthResolveOrder;
			return true;
		case EPosLedgerSource.SwitchControl | EPosLedgerSource.LiveControlling:
			order = s_mainControlSwitchResolveOrder;
			return true;
		case EPosLedgerSource.SwitchControl | EPosLedgerSource.Mount | EPosLedgerSource.LiveControlling:
			order = s_mountContextResolveOrder;
			return true;
		case EPosLedgerSource.Photo | EPosLedgerSource.LiveControlling:
			order = s_photoEnterResolveOrder;
			return true;
		case EPosLedgerSource.LiveControlling:
			order = s_liveMapResolveOrder;
			return true;
		case EPosLedgerSource.ServerSync | EPosLedgerSource.ServerSceneBirth | EPosLedgerSource.ClientSceneBirth | EPosLedgerSource.LiveControlling:
			order = s_entityCreateResolveOrder;
			return true;
		default:
			order = null;
			return false;
		}
	}

	private static int GetSlotIndex(EPosLedgerSource source)
	{
		return source switch
		{
			EPosLedgerSource.ServerSync => 0, 
			EPosLedgerSource.ServerSceneBirth => 1, 
			EPosLedgerSource.ClientSceneBirth => 2, 
			EPosLedgerSource.ClientPostTransfer => 3, 
			EPosLedgerSource.SwitchControl => 4, 
			EPosLedgerSource.Mount => 5, 
			EPosLedgerSource.Photo => 6, 
			EPosLedgerSource.LiveControlling => 7, 
			_ => -1, 
		};
	}

	private static EPosLedgerSource IndexToSource(int index)
	{
		return index switch
		{
			0 => EPosLedgerSource.ServerSync, 
			1 => EPosLedgerSource.ServerSceneBirth, 
			2 => EPosLedgerSource.ClientSceneBirth, 
			3 => EPosLedgerSource.ClientPostTransfer, 
			4 => EPosLedgerSource.SwitchControl, 
			5 => EPosLedgerSource.Mount, 
			6 => EPosLedgerSource.Photo, 
			7 => EPosLedgerSource.LiveControlling, 
			_ => EPosLedgerSource.None, 
		};
	}
}
