namespace Slate.ActionClips
{
	public class CharacterSubCutscene : SubCutscene, ICutscenePreload
	{
		public string CharacterSuffix;

		private GameObject character;

		private string GetPrefabPath()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(CharacterSuffix))
					{
						return null;
					}
					break;
				case 1:
					return ZString.Format((string)("Cutscenes/Cutscene_6000_{0}.prefab"), (string)(CharacterSuffix));
				}
				num = 1;
			}
		}

		public void GetDependencies(List<string> lstRes)
		{
			int num = 0;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					lstRes.Add(text);
					return;
				case 2:
					if (!lstRes.Contains(text))
					{
						num = 1;
						continue;
					}
					return;
				}
				text = ((CharacterSubCutscene)(this)).GetPrefabPath();
				if (!string.IsNullOrEmpty(text))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		protected override void OnRootEnabled()
		{
			int num = 0;
			CharacterSubCutscene characterSubCutscene3 = default;
			object obj2 = default;
			Cutscene cutscene = default;
			CharacterSubCutscene characterSubCutscene2 = default;
			GameObject gameObject = default;
			while (true)
			{
				CharacterSubCutscene characterSubCutscene;
				object obj;
				switch (num)
				{
				case 2:
					characterSubCutscene3.character = (GameObject)obj2;
					if ((UnityEngine.Object)(character))
					{
						num = 3;
						continue;
					}
					goto IL_0127;
				case 3:
					((GameObject)(character)).SetActive((((byte)(1))) != 0);
					((Transform)(((GameObject)(character)).transform)).SetParent((Transform)(((UnityEngine.Component)(cutscene)).transform), (((byte)(0))) != 0);
					subCutscene = ((GameObject)(character)).GetComponent<Cutscene>();
					((Cutscene)(subCutscene)).Validate();
					((Slate.ActionClip)(this)).TryMatchSubClipLength();
					goto IL_0127;
				case 5:
					characterSubCutscene = characterSubCutscene2;
					obj = UnityEngine.Object.Instantiate((GameObject)(gameObject));
					goto IL_014a;
				case 1:
					characterSubCutscene = characterSubCutscene2;
					obj = null;
					goto IL_014a;
				case 4:
					{
						((Slate.ActionClip)(this)).OnRootEnabled();
						return;
					}
					IL_014a:
					obj2 = obj;
					characterSubCutscene3 = characterSubCutscene;
					num = 2;
					continue;
					IL_0127:
					num = 4;
					continue;
				}
				cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
				gameObject = ResManager.LoadPrefab((string)(((CharacterSubCutscene)(this)).GetPrefabPath()));
				if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
				{
					characterSubCutscene2 = this;
					num = 1;
				}
				else
				{
					characterSubCutscene2 = this;
					num = 5;
				}
			}
		}

		protected override void OnRootDisabled()
		{
						goto __obf_state_515_default;
			__obf_state_515_default:
				{
					Cutscene cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
					subCutscene = ((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(cutscene)).transform)).Find((string)("HACK_EMPTY_SUBCUTSCENE")))).GetComponent<Cutscene>();
					((Slate.ActionClip)(this)).TryMatchSubClipLength();
					if ((UnityEngine.Object)(character))
					{
						goto __obf_state_515_2;
					}
					goto IL_0091;
				}
			__obf_state_515_2:
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(character));
				goto IL_0091;
			__obf_state_515_1:
				{
					((SubCutscene)(this)).OnRootDisabled();
					return;
				}
			IL_0091:
				goto __obf_state_515_1;


		}
	}
}
