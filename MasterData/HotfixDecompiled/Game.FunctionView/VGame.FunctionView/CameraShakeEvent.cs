namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class CameraShakeEvent : AEvent<Evt_CameraShake>
	{
		protected override void Run(Scene scene, Evt_CameraShake args)
		{
			int num = 2;
			CameraComponent cameraComponent = default;
			CCameraShake cCameraShake = default;
			CShakeConf current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					if (cameraComponent != null)
					{
						num = 0;
						break;
					}
					return;
				default:
					cCameraShake = ((TbCameraShake)(((Tables)(CfgManager.tables)).TbCameraShake)).GetOrDefault((args.ShakeId));
					if (cCameraShake != null)
					{
						num = 1;
						break;
					}
					return;
				case 0:
				{
					NoiseSettings noiseSettings = null;
					ECameraTemplateType eCameraTemplateType = ((CameraComponent)(cameraComponent)).curCamPos;
					List<CShakeConf>.Enumerator enumerator = ((CCameraShake)(cCameraShake)).CameraShakeConf.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									noiseSettings = AssetCache.GetCachedAssetAutoLoad<NoiseSettings>((string)(((CShakeConf)(current)).Profile));
									if ((UnityEngine.Object)(noiseSettings) == (UnityEngine.Object)(null))
									{
										num = 4;
										break;
									}
									goto IL_01b8;
								case 4:
									Log.Error((string)(ZString.Format((string)("CameraShake File load fail {0}"), (string)(((CShakeConf)(current)).Profile))));
									goto IL_01b8;
								case 2:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 5;
									break;
								case 0:
									if (!((IEnumerable<ECameraTemplateType>)(((CShakeConf)(current)).EnableVCams)).Contains((ECameraTemplateType)(999)))
									{
										goto end_IL_00a1;
									}
									goto IL_01ac;
								default:
									current = enumerator.Current;
									if (!((IEnumerable<ECameraTemplateType>)(((CShakeConf)(current)).EnableVCams)).Contains((ECameraTemplateType)((int)eCameraTemplateType)))
									{
										num = 0;
										break;
									}
									goto IL_01ac;
								case 3:
									if (!string.IsNullOrEmpty(((CShakeConf)(current)).Profile))
									{
										num = 1;
										break;
									}
									noiseSettings = null;
									goto IL_01b8;
								case 6:
									{
										Log.Info((string)(ZString.Concat((string)("StartShake Evt_CameraShake"), (string)(" "), (string)(((CShakeConf)(current)).Duration.ToString()), (string)(" "), (((CShakeConf)(current)).DampDuration))));
										((CameraComponent)(cameraComponent)).StartShake((((CShakeConf)(current)).Duration), (((CShakeConf)(current)).DampDuration), (((CShakeConf)(current)).XOffset), (((CShakeConf)(current)).YOffset), (((CShakeConf)(current)).ZOffset), (((CShakeConf)(current)).XRotoffset), (((CShakeConf)(current)).YRotoffset), (((CShakeConf)(current)).ZRotoffset), (NoiseSettings)(noiseSettings));
										return;
									}
									IL_01b8:
									num = 6;
									break;
									IL_01ac:
									num = 3;
									break;
								}
								continue;
								end_IL_00a1:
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
				}
			}
		}
	}
}
