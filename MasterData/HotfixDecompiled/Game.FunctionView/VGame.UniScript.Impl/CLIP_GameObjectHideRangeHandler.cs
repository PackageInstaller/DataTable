namespace VGame.UniScript.Impl
{
	public class CLIP_GameObjectHideRangeHandler : AActionClipHandler<CLIP_GameObjectHide>
	{
		public override void OnEnter(CLIP_GameObjectHide clip)
		{
			int num = 4;
			VirtualSkeletonPointComponent virtualSkeletonPointComponent = default;
			FxInfo fxInfo = default;
			Effect effect = default;
			int num2 = default;
			Scene scene2 = default;
			UnitView unitView = default;
			GameObjectComponent gameObjectComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
				{
					Transform transform = ((VirtualSkeletonPointComponent)(virtualSkeletonPointComponent)).GetEffectPointByID((clip.pointId));
					fxInfo = new FxInfo
					{
						path = ((Effect)(effect)).EffectPrefab,
						pos = ((Transform)(transform)).position,
						unitFromId = num2
					};
					scene2 = BattleViewActor.Scene;
					if (scene2 != null)
					{
						num = 2;
						break;
					}
					return;
				}
				default:
					num2 = BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					unitView = UnitViewRegistry.ViewOf((num2));
					if (unitView == null)
					{
						obj2 = null;
						goto IL_01bd;
					}
					num = 0;
					break;
				case 5:
					Log.Error((string)(ZString.Format((string)("特效未找到, id: {0}"), (clip.effectId))));
					return;
				case 3:
					virtualSkeletonPointComponent = ((Entity)(unitView)).GetComponent<VirtualSkeletonPointComponent>();
					if (virtualSkeletonPointComponent == null)
					{
						return;
					}
					num = 1;
					break;
				case 6:
					((GameObjectComponent)(gameObjectComponent)).SetChildObjShowState((List<string>)(clip.pathList), (((byte)(0))) != 0);
					if (clip.effectId == 0)
					{
						return;
					}
					num = 8;
					break;
				case 0:
					obj2 = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
					goto IL_01bd;
				case 8:
					effect = ((TbEffect)(((Tables)(CfgManager.tables)).TbEffect)).GetOrDefault((clip.effectId));
					num = ((effect != null) ? 3 : 5);
					break;
				case 7:
					gameObjectComponent = (GameObjectComponent)obj;
					if (gameObjectComponent == null)
					{
						return;
					}
					num = 6;
					break;
				case 2:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene scene = scene2;
						Evt_ShowFx evt_ShowFx = new Evt_ShowFx
						{
							FxInfo = fxInfo
						};
						TraceRt.ViewEnter((436169071));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowFx));
						TraceRt.ViewExit();
						return;
					}
					IL_01bd:
					obj = obj2;
					num = 7;
					break;
				}
			}
		}
	}
}
