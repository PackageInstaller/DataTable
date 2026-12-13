using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace BlackJack.BJFramework.Runtime;

public class WwiseBanksManifestAsset : ScriptableObject
{
	[Serializable]
	public class WwiseAkBank
	{
		[FormerlySerializedAs("ShortName")]
		public string SoundBankName;

		[FormerlySerializedAs("Events")]
		public List<WwiseAkEvent> EventList = new List<WwiseAkEvent>();
	}

	[Serializable]
	public class WwiseAkEvent
	{
		public enum DurationTypeEnum
		{
			OneShot,
			Infinite
		}

		[FormerlySerializedAs("Id")]
		public uint ID;

		public string Name;

		public DurationTypeEnum DurationType;

		[FormerlySerializedAs("DurationMax")]
		public float Duration;

		public HashSet<string> SoundBankList = new HashSet<string>();
	}

	[Serializable]
	public class WwiseAkSwitch
	{
		public string GroupName;

		public List<string> ValueNames = new List<string>();
	}

	[FormerlySerializedAs("Banks")]
	public List<WwiseAkBank> SoundBankList;

	public List<WwiseAkSwitch> SwitchGroups;
}
