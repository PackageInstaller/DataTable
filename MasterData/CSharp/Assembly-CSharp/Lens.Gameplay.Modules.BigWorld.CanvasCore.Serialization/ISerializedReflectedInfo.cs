using System.Reflection;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;

public interface ISerializedReflectedInfo : ISerializationCallbackReceiver
{
	MemberInfo AsMemberInfo();

	string AsString();
}
