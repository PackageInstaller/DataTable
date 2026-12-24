namespace VGame.UniScript.Impl
{
	public class CLIP_HorizontalCommonCameraHandler : AActionClipHandler<CLIP_HorizontalCommonCamera>
	{
		public override void OnEnter(CLIP_HorizontalCommonCamera clip)
		{
			int num = 0;
			CameraComponent cameraComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					clip.bSet = (byte)(0) != 0;
					cameraComponent = CLIP_HorizontalCommonCameraHandler.CameraOf((CLIP_HorizontalCommonCamera)(clip));
					if (cameraComponent == null)
					{
						return;
					}
					break;
				case 1:
					((CameraComponent)(cameraComponent)).SetHorizontalCommonCamera((((byte)(1))) != 0);
					clip.bSet = (byte)(1) != 0;
					return;
				}
				num = 1;
			}
		}

		public override void OnExit(CLIP_HorizontalCommonCamera clip)
		{
			int num = 1;
			CameraComponent cameraComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					CameraComponent cameraComponent2 = CLIP_HorizontalCommonCameraHandler.CameraOf((CLIP_HorizontalCommonCamera)(clip));
					if (cameraComponent2 == null)
					{
						cameraComponent = cameraComponent2;
						num = 3;
					}
					else
					{
						cameraComponent = cameraComponent2;
						num = 0;
					}
					break;
				}
				case 3:
					num = 4;
					break;
				default:
					if (clip.bSet)
					{
						num = 5;
						break;
					}
					goto IL_0087;
				case 4:
					clip.bSet = (byte)(0) != 0;
					goto IL_0087;
				case 0:
					((CameraComponent)(cameraComponent)).SetHorizontalCommonCamera((((byte)(0))) != 0);
					goto case 3;
				case 2:
					{
						TraceRt.ViewEnter((312653956));
						((AActionClipHandler<CLIP_HorizontalCommonCamera>)(this)).OnExit((CLIP_HorizontalCommonCamera)(clip));
						TraceRt.ViewExit();
						return;
					}
					IL_0087:
					num = 2;
					break;
				}
			}
		}

		public override void OnRootDestroyed(CLIP_HorizontalCommonCamera clip)
		{
			int num = 0;
			CameraComponent cameraComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					CameraComponent cameraComponent = CLIP_HorizontalCommonCameraHandler.CameraOf((CLIP_HorizontalCommonCamera)(clip));
					if (cameraComponent == null)
					{
						cameraComponent2 = cameraComponent;
						num = 5;
					}
					else
					{
						cameraComponent2 = cameraComponent;
						num = 4;
					}
					break;
				}
				case 4:
					((CameraComponent)(cameraComponent2)).SetHorizontalCommonCamera((((byte)(0))) != 0);
					goto case 5;
				default:
					if (clip.bSet)
					{
						num = 3;
						break;
					}
					goto IL_0056;
				case 5:
					num = 1;
					break;
				case 1:
					clip.bSet = (byte)(0) != 0;
					goto IL_0056;
				case 2:
					{
						TraceRt.ViewEnter((95797390));
						((AActionClipHandler<CLIP_HorizontalCommonCamera>)(this)).OnRootDestroyed((CLIP_HorizontalCommonCamera)(clip));
						TraceRt.ViewExit();
						return;
					}
					IL_0056:
					num = 2;
					break;
				}
			}
		}

		private static CameraComponent CameraOf(CLIP_HorizontalCommonCamera clip)
		{
			int num = 1;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Scene scene2 = BattleViewActor.Scene;
					if (scene2 == null)
					{
						scene = scene2;
						num = 3;
					}
					else
					{
						scene = scene2;
						num = 0;
					}
					break;
				}
				default:
					if (BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor)) == 0)
					{
						return null;
					}
					num = 2;
					break;
				case 3:
					return null;
				case 0:
					return ((Entity)(scene)).GetComponent<CameraComponent>();
				}
			}
		}
	}
}
