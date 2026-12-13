using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneActorMultiFormConfig : MonoBehaviour
{
	[Serializable]
	public class FormConfig
	{
		public int id;

		public int showId;

		public GameObject root;

		public CharacterMotionsSetting motionsSetting;

		public bool canNotHitBack;
	}

	public List<FormConfig> formList = new List<FormConfig>();
}
