using System;
using UnityEngine;
using UnityEngine.Events;

namespace AVG3DSystem;

[Serializable]
public class VirtualCameraEvent : UnityEvent<AVG3DVirtualCameraManager, GameObject>
{
}
