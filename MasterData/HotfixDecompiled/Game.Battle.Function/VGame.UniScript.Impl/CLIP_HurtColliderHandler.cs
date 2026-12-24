namespace VGame.UniScript.Impl
{
	public class CLIP_HurtColliderHandler : AActionClipHandler<CLIP_HurtCollider>
	{
		public override void OnEnter(CLIP_HurtCollider clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0030;
			IL_0030:
			num = 2;
			goto IL_0009;
			IL_0009:
			Unit unit = default;
			ColliderComponent colliderComponent = default;
			FrameCollider current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						goto IL_001e;
					}
					return;
				case 1:
				{
					Timeline timeline = ((ActionClip)(clip)).root as Timeline;
					List<FrameCollider>.Enumerator enumerator = clip.frameColliders.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (clip.frameColliders.Count > 0)
									{
										num = 1;
										continue;
									}
									return;
								case 1:
									((ColliderComponent)(colliderComponent)).SetHurtColliders((List<ColliderInfo>)(current.colliders));
									return;
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 4;
									continue;
								case 2:
									colliderComponent = ((Entity)(unit)).GetComponent<ColliderComponent>();
									if (colliderComponent != null)
									{
										num = 3;
										continue;
									}
									return;
								}
								current = enumerator.Current;
								if (((Timeline)(timeline)).currentFrame != current.frame)
								{
									break;
								}
								num = 2;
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
				}
				break;
				IL_001e:
				num = 1;
			}
			TraceRt.E0((3250268));
			goto IL_0030;
		}
	}
}
