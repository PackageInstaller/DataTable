using System.Collections.Generic;
using UnityEngine;

public class InvokeAction : MonoBehaviour
{
	public EventDelegate eventDelegate;

	public void Invoke()
	{
		if (eventDelegate != null)
		{
			EventDelegate.Execute(new List<EventDelegate> { eventDelegate });
		}
	}
}
