namespace VGame.ModelView
{
	public class SceneObjManager : MonoBehaviour
	{
		[Serializable]
		public class GameObjectArray
		{
			public GameObject[] goList;
		}

		public List<GameObject> m_FurnituresList = new List<GameObject>();

		public GameObjectArray[] m_PartsList;

		private bool _isInitPrefabLightmapData;

		private SceneSubLevel _curSceneSubLevel;

		public void InitLightmapData()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_isInitPrefabLightmapData)
					{
						return;
					}
					break;
				case 0:
					_isInitPrefabLightmapData = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
				num = 0;
			}
		}

		public void ShowItemBySubLevel(SceneSubLevel sceneSubLevel)
		{
			int num = 27;
			GameObject gameObject2 = default;
			int num4 = default;
			int num3 = default;
			int num5 = default;
			GameObject[] array = default;
			int num6 = default;
			GameObject[] goList = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((GameObject)(((UnityEngine.Component)(((Transform)(((GameObject)(gameObject2)).transform)).parent)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_040c;
				case 31:
					if (num4 < 0)
					{
						goto IL_03d6;
					}
					num = 15;
					continue;
				case 1:
					num4 = (int)(sceneSubLevel - (1));
					num3 = num4;
					if (sceneSubLevel != SceneSubLevel.None)
					{
						num = 24;
						continue;
					}
					goto IL_013b;
				case 30:
					num3 = m_PartsList.Length - (1);
					break;
				case 2:
					num3 = m_PartsList.Length - (1);
					goto IL_05cd;
				case 37:
					if (num5 >= array.Length)
					{
						goto IL_012f;
					}
					num = 16;
					continue;
				case 21:
					if (num4 >= 0)
					{
						goto IL_05cd;
					}
					goto IL_05d9;
				case 4:
					if (num4 < m_FurnituresList.Count)
					{
						num = 31;
						continue;
					}
					goto IL_03d6;
				case 13:
					if (num3 < m_PartsList.Length)
					{
						num = 21;
						continue;
					}
					goto IL_05d9;
				case 29:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0177;
				case 25:
					array = m_PartsList[num6].goList;
					num5 = 0;
					goto IL_0177;
				case 0:
					goList = m_PartsList[num3].goList;
					num6 = 0;
					goto IL_01e8;
				case 12:
					((GameObject)(gameObject2)).SetActive((((byte)(0))) != 0);
					goto IL_0467;
				case 20:
					((GameObject)(gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_016b;
				case 22:
					UnityEngine.Debug.LogError((ZString.Format((string)("FurnituresList.Count != m_PartsList.Count FurnituresList.Count {0} m_PartsList.Count {1}"), (m_FurnituresList.Count), (m_PartsList.Length))));
					goto IL_02b7;
				case 26:
					UnityEngine.Debug.LogError((ZString.Format((string)("scene sublevel error: sublevel {0} furnitures count {1}. "), (num4), (m_FurnituresList.Count))));
					return;
				default:
					if (_curSceneSubLevel == sceneSubLevel)
					{
						return;
					}
					num = 19;
					continue;
				case 10:
					if (!(UnityEngine.Object)(m_FurnituresList[num2]) == (UnityEngine.Object)(null))
					{
						num = 38;
						continue;
					}
					goto IL_0659;
				case 32:
					if (!((GameObject)(((UnityEngine.Component)(((Transform)(((GameObject)(gameObject2)).transform)).parent)).gameObject)).activeSelf)
					{
						num = 6;
						continue;
					}
					goto IL_040c;
				case 9:
					num6 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01e8;
				case 34:
					num4 = ExprUtility.Subtract((m_FurnituresList.Count), (1));
					num3 = m_PartsList.Length - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0400;
				case 36:
					((SceneObjManager)(this)).InitLightmapData();
					goto IL_047f;
				case 11:
					if (num3 >= m_PartsList.Length)
					{
						num = 30;
						continue;
					}
					break;
				case 3:
					array = goList;
					num5 = 0;
					goto IL_0540;
				case 38:
					((GameObject)(m_FurnituresList[num2])).SetActive((((num2 == num4) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0659;
				case 18:
					num5 += 1;
					goto IL_0540;
				case 17:
					num2 += 1;
					goto IL_04c8;
				case 7:
					if ((UnityEngine.Object)(((Transform)(((GameObject)(gameObject2)).transform)).parent) != (UnityEngine.Object)(null))
					{
						num = 32;
						continue;
					}
					goto IL_040c;
				case 24:
					if (num4 >= m_FurnituresList.Count)
					{
						goto IL_013b;
					}
					goto IL_0400;
				case 19:
					_curSceneSubLevel = sceneSubLevel;
					if (!_isInitPrefabLightmapData)
					{
						num = 36;
						continue;
					}
					goto IL_047f;
				case 14:
					if (num6 != num3)
					{
						num = 33;
						continue;
					}
					goto IL_012f;
				case 23:
					num = ((num6 >= m_PartsList.Length) ? 3 : 14);
					continue;
				case 16:
					gameObject2 = array[num5];
					if (!(UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					goto IL_0467;
				case 33:
					if (m_PartsList[num6] != null)
					{
						num = 25;
						continue;
					}
					goto IL_012f;
				case 5:
					gameObject = array[num5];
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 20;
						continue;
					}
					goto IL_016b;
				case 8:
					if (num5 < array.Length)
					{
						num = 5;
						continue;
					}
					return;
				case 15:
					num2 = 0;
					goto IL_04c8;
				case 35:
					num = ((num2 >= m_FurnituresList.Count) ? 13 : 10);
					continue;
				case 28:
					{
						UnityEngine.Debug.Log((ZString.Format((string)("cur sceneSubLevel {0}"), (SceneSubLevel)((int)_curSceneSubLevel))));
						if (m_FurnituresList.Count != m_PartsList.Length)
						{
							num = 22;
							continue;
						}
						goto IL_02b7;
					}
					IL_0177:
					num = 37;
					continue;
					IL_03d6:
					num = 26;
					continue;
					IL_05d9:
					num = 2;
					continue;
					IL_012f:
					num = 9;
					continue;
					IL_040c:
					num = 12;
					continue;
					IL_05cd:
					num = 0;
					continue;
					IL_04c8:
					num = 35;
					continue;
					IL_0540:
					num = 8;
					continue;
					IL_047f:
					num = 28;
					continue;
					IL_0400:
					num = 11;
					continue;
					IL_0659:
					num = 17;
					continue;
					IL_013b:
					num = 34;
					continue;
					IL_02b7:
					num = 1;
					continue;
					IL_016b:
					num = 18;
					continue;
					IL_0467:
					num = 29;
					continue;
					IL_01e8:
					num = 23;
					continue;
				}
				num = 4;
			}
		}
	}
}
