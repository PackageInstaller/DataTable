using System;
using System.Collections.Generic;
using UnityEngine;

public class LobbyTimelineBindingsComponent : MonoBehaviour
{
	[Serializable]
	public class TrackBinding
	{
		public string trackType;

		public Type bindingType;

		public UnityEngine.Object boundObject;

		public string trackName;

		public bool isControlTrack;
	}

	[SerializeField]
	public List<TrackBinding> trackBindings = new List<TrackBinding>();
}
