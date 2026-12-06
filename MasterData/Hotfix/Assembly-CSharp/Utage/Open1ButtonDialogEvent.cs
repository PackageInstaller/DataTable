using System;
using UnityEngine.Events;

namespace Utage;

[Serializable]
public class Open1ButtonDialogEvent : UnityEvent<string, ButtonEventInfo>
{
}
