using System.Reflection;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;

public interface ISerializedMethodBaseInfo : ISerializedReflectedInfo, ISerializationCallbackReceiver
{
	MethodBase GetMethodBase();

	bool HasChanged();
}
