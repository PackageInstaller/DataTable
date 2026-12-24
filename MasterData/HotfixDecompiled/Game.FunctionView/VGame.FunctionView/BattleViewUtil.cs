namespace VGame.FunctionView
{
	public static class BattleViewUtil
	{
		public static void OpenTeamPreset(PresetTeamData preset)
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("BoardEditorPanelPanel"), (TeamSaveData)(preset.info), (0), (VGame.Battle.Model.TeamExtraBuildData)(preset.data), (eBoardEditorOpenMode)(0), (string)(string.Empty), (EWindowOpenOption)(0)))).Coroutine();
		}

		public static Vector3 GetAttackPoint(int attackerId, int attackPoint, TSVector attackerPosition, int skillGraphId, int subSkillIndex)
		{
			int num = 3;
			Transform transform = default;
			VirtualSkeletonPointComponent virtualSkeletonPointComponent = default;
			UnitView unitView = default;
			Vector3 result = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					transform = ((VirtualSkeletonPointComponent)(virtualSkeletonPointComponent)).GetAtkVirtualPoint((attackPoint));
					num = ((!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null)) ? 1 : 5);
					continue;
				case 7:
					num = ((((UnitView)(unitView)).Type != (EEntityType)2) ? 4 : 6);
					continue;
				case 1:
					result = ((Transform)(transform)).position;
					break;
				default:
					unitView = UnitViewRegistry.ViewOf((attackerId));
					num = ((unitView == null) ? 2 : 7);
					continue;
				case 4:
					result = Vector3.zero;
					virtualSkeletonPointComponent = ((Entity)(unitView)).GetComponent<VirtualSkeletonPointComponent>();
					if (virtualSkeletonPointComponent != null)
					{
						num = 0;
						continue;
					}
					return result;
				case 2:
					return Vector3.zero;
				case 6:
					return (attackerPosition).ToVector3();
				case 5:
					Log.Error((string)(ZString.Format((string)("攻击挂点未找到: pointID = {0}, 角色: {1}, 技能:{2}, 子技能Index: {3}"), (attackPoint), (((UnitView)(unitView)).ConfigId), (skillGraphId), (subSkillIndex))));
					break;
				}
				break;
			}
			return result;
		}

		public static void SwitchFaceLod(int logicId, int lod)
		{
			int num = 4;
			GameObjectComponent gameObjectComponent2 = default;
			UnitView unitView = default;
			object obj4 = default;
			CharMaterialController charMaterialController = default;
			object obj3 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					return;
				case 6:
					obj = ((GameObjectComponent)(gameObjectComponent2)).GameObject;
					goto IL_00c7;
				case 0:
					return;
				case 1:
					obj = null;
					goto IL_00c7;
				default:
					unitView = UnitViewRegistry.ViewOf((logicId));
					if (unitView == null)
					{
						return;
					}
					num = 8;
					break;
				case 7:
				{
					CharMaterialController charMaterialController2 = ((GameObject)(obj4)).GetComponentInChildren<CharMaterialController>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if ((object)charMaterialController2 == null)
					{
						charMaterialController = charMaterialController2;
						num = 0;
					}
					else
					{
						charMaterialController = charMaterialController2;
						num = 3;
					}
					break;
				}
				case 2:
				{
					object obj2 = obj3;
					if (obj2 == null)
					{
						obj4 = obj2;
						num = 5;
					}
					else
					{
						obj4 = obj2;
						num = 7;
					}
					break;
				}
				case 8:
				{
					GameObjectComponent gameObjectComponent = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent == null)
					{
						gameObjectComponent2 = gameObjectComponent;
						num = 1;
					}
					else
					{
						gameObjectComponent2 = gameObjectComponent;
						num = 6;
					}
					break;
				}
				case 3:
					{
						((CharMaterialController)(charMaterialController)).SwitchFaceLod((lod));
						return;
					}
					IL_00c7:
					obj3 = obj;
					num = 2;
					break;
				}
			}
		}

		public static void RestoreFaceLod(Game.Base.UniScript.TL.ActionClip clip)
		{
			BattleViewUtil.SwitchFaceLod((Game.Base.UniScript.TL.ActionClip)(clip), (BattleScriptComponentViewSystem.GetBaseFaceLod((Scene)(BattleViewActor.Scene))));
		}

		public static void SwitchFaceLod(Game.Base.UniScript.TL.ActionClip clip, int lod)
		{
			int num = 15;
			int num4 = default;
			Timeline timeline = default;
			List<TimelineGroup> list = default;
			object obj4 = default;
			int num3 = default;
			object obj5 = default;
			int num2 = default;
			TimelineGroup timelineGroup2 = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 4:
					num4 = BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					if (num4 != 0)
					{
						num = 0;
						continue;
					}
					return;
				default:
				{
					Timeline obj2 = ((Game.Base.UniScript.TL.ActionClip)(clip)).root as Timeline;
					if (obj2 == null)
					{
						timeline = obj2;
						num = 1;
					}
					else
					{
						timeline = obj2;
						num = 3;
					}
					continue;
				}
				case 6:
					list = (List<TimelineGroup>)obj4;
					if (list != null)
					{
						num = 8;
						continue;
					}
					goto IL_0120;
				case 11:
					num3 = BattleViewActor.ParentIdOf((IActor)(obj5));
					if (num3 != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00a0;
				case 7:
					if (!BattleViewUtil.ContainsActorBefore((List<TimelineGroup>)(list), (num2), (num3)))
					{
						num = 12;
						continue;
					}
					goto IL_00a0;
				case 10:
					obj = ((TimelineGroup)(timelineGroup2)).actor;
					break;
				case 8:
					if (list.Count == 0)
					{
						goto IL_0120;
					}
					num = 2;
					continue;
				case 9:
				{
					TimelineGroup timelineGroup = list[num2];
					if (timelineGroup == null)
					{
						timelineGroup2 = timelineGroup;
						num = 14;
					}
					else
					{
						timelineGroup2 = timelineGroup;
						num = 10;
					}
					continue;
				}
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01b1;
				case 0:
					BattleViewUtil.SwitchFaceLod((num4), (lod));
					return;
				case 13:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_01b1;
				case 12:
					BattleViewUtil.SwitchFaceLod((num3), (lod));
					goto IL_00a0;
				case 1:
					obj3 = null;
					goto IL_01eb;
				case 3:
					obj3 = timeline.groups;
					goto IL_01eb;
				case 5:
					if (num2 < list.Count)
					{
						num = 9;
						continue;
					}
					return;
				case 14:
					{
						obj = null;
						break;
					}
					IL_01eb:
					obj4 = obj3;
					num = 6;
					continue;
					IL_01b1:
					num = 5;
					continue;
					IL_00a0:
					num = 13;
					continue;
					IL_0120:
					num = 4;
					continue;
				}
				obj5 = obj;
				num = 11;
			}
		}

		private static bool ContainsActorBefore(List<TimelineGroup> groups, int end, int logicId)
		{
			int num = 5;
			int num2 = default;
			object obj2 = default;
			TimelineGroup timelineGroup2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_0084;
				case 2:
					obj = null;
					goto IL_00e1;
				case 1:
					return (byte)(1) != 0;
				case 0:
					num2 += 1;
					goto IL_0084;
				case 7:
					num = ((BattleViewActor.ParentIdOf((IActor)(obj2)) == logicId) ? 1 : 0);
					break;
				case 6:
					obj = ((TimelineGroup)(timelineGroup2)).actor;
					goto IL_00e1;
				case 3:
					num = ((num2 < end) ? 8 : 4);
					break;
				case 8:
				{
					TimelineGroup timelineGroup = groups[num2];
					if (timelineGroup == null)
					{
						timelineGroup2 = timelineGroup;
						num = 2;
					}
					else
					{
						timelineGroup2 = timelineGroup;
						num = 6;
					}
					break;
				}
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_00e1:
					obj2 = obj;
					num = 7;
					break;
					IL_0084:
					num = 3;
					break;
				}
			}
		}

		public static void SwitchFaceLod(Scene scene, int lod)
		{
			if (scene == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				Dictionary<int, UnitView>.ValueCollection.Enumerator enumerator = UnitViewRegistry.All.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						BattleViewUtil.SwitchFaceLod((((UnitView)(enumerator.Current)).LogicId), (lod));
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
			}
		}
	}
}
