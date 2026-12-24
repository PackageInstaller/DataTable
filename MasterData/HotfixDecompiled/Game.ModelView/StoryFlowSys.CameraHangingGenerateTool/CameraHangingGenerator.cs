namespace StoryFlowSys.CameraHangingGenerateTool
{
	public static class CameraHangingGenerator
	{
		public static GameObject GenerateCameraHangingsInCharacter(GameObject character)
		{
			int num = 2;
			Transform transform2 = default;
			List<CEditorHangingBoneName> list = default;
			CEditorHangingBoneName current = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(character) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 1;
					break;
				case 3:
					transform2 = ((Transform)(((GameObject)(character)).transform)).Find((string)("Root"));
					if (!(UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return null;
				case 0:
					if (list.Count == 0)
					{
						goto IL_00bb;
					}
					num = 3;
					break;
				case 1:
					list = ((TbCEditorHangingBoneName)(((Tables)(CfgManager.tables)).TbCEditorHangingBoneName)).DataList;
					if (list != null)
					{
						num = 0;
						break;
					}
					goto IL_00bb;
				case 4:
					{
						GameObject gameObject = new GameObject("StaticHangings");
						((Transform)(((GameObject)(gameObject)).transform)).parent = (Transform)(((GameObject)(character)).transform);
						((Transform)(((GameObject)(gameObject)).transform)).localPosition = (Vector3.zero);
						((Transform)(((GameObject)(gameObject)).transform)).localRotation = (Quaternion.identity);
						((Transform)(((GameObject)(gameObject)).transform)).localScale = (Vector3.one);
						List<CEditorHangingBoneName>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										return character;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										transform = StorySceneManager.FindChildInTransform((Transform)(transform2), (string)(((CEditorHangingBoneName)(current)).BoneName), (List<string>)(new List<string>()));
										if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
										{
											num = 3;
											continue;
										}
										break;
									case 3:
									{
										GameObject gameObject2 = new GameObject(((CEditorHangingBoneName)(current)).HangingName);
										((Transform)(((GameObject)(gameObject2)).transform)).parent = (Transform)(((GameObject)(gameObject)).transform);
										((Transform)(((GameObject)(gameObject2)).transform)).position = (((Transform)(((UnityEngine.Component)(transform)).transform)).position);
										((Transform)(((GameObject)(gameObject2)).transform)).rotation = (((Transform)(((UnityEngine.Component)(transform)).transform)).rotation);
										((Transform)(((GameObject)(gameObject2)).transform)).localScale = (Vector3.one);
										break;
									}
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_00bb:
					return null;
				}
			}
		}
	}
}
