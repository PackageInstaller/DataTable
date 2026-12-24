namespace VGame.UniScript.Impl
{
	public class CLIP_GameObjectShowHandler : AActionClipHandler<CLIP_GameObjectShow>
	{
		public override void OnEnter(CLIP_GameObjectShow clip)
		{
			int num = 6;
			VirtualSkeletonPointComponent virtualSkeletonPointComponent = default;
			UnitView unitView = default;
			GameObjectComponent gameObjectComponent = default;
			object obj2 = default;
			int num2 = default;
			FxInfo fxInfo = default;
			Effect effect = default;
			Scene scene2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 8:
					virtualSkeletonPointComponent = ((Entity)(unitView)).GetComponent<VirtualSkeletonPointComponent>();
					if (virtualSkeletonPointComponent == null)
					{
						return;
					}
					num = 1;
					break;
				case 2:
					obj = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
					goto IL_01c9;
				case 5:
					gameObjectComponent = (GameObjectComponent)obj2;
					if (gameObjectComponent == null)
					{
						return;
					}
					num = 7;
					break;
				default:
					num2 = BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					unitView = UnitViewRegistry.ViewOf((num2));
					if (unitView == null)
					{
						obj = null;
						goto IL_01c9;
					}
					num = 2;
					break;
				case 3:
					Log.Error((string)(ZString.Format((string)("特效未找到, id: {0}"), (clip.effectId))));
					return;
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
						num = 4;
						break;
					}
					return;
				}
				case 0:
					effect = ((TbEffect)(((Tables)(CfgManager.tables)).TbEffect)).GetOrDefault((clip.effectId));
					num = ((effect != null) ? 8 : 3);
					break;
				case 7:
					((GameObjectComponent)(gameObjectComponent)).SetChildObjShowState((List<string>)(clip.pathList), (((byte)(1))) != 0);
					if (clip.effectId != 0)
					{
						num = 0;
						break;
					}
					return;
				case 4:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene scene = scene2;
						Evt_ShowFx evt_ShowFx = new Evt_ShowFx
						{
							FxInfo = fxInfo
						};
						TraceRt.ViewEnter((528131574));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowFx));
						TraceRt.ViewExit();
						return;
					}
					IL_01c9:
					obj2 = obj;
					num = 5;
					break;
				}
			}
		}
	}
}
