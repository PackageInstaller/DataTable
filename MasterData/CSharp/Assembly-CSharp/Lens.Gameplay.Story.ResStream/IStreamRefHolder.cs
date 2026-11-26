using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Story.ResStream;

public interface IStreamRefHolder
{
	EStreamRefHolder HolderKind { get; }

	void CaptureStreamRefs(List<StreamRefSlot> outSlots);

	void RestoreStreamRef(int slot, Transform target);
}
