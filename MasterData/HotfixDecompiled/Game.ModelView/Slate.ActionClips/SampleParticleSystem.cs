namespace Slate.ActionClips
{
	[Category("Control")]
	public class SampleParticleSystem : DirectorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[Required]
		public ParticleSystem particles;

		[Tooltip("If true, then particles simulation will be time synced with the cutscene, otherwise simulation will take place independently")]
		public bool simulationSync = (byte)(1) != 0;

		private ParticleSystem.EmissionModule em;

		public override string info
		{
			get
			{
				int num = 5;
				object obj9 = default;
				object obj8 = default;
				object obj2 = default;
				object obj5 = default;
				object obj4 = default;
				object format = default;
				object arg = default;
				object arg2 = default;
				while (true)
				{
					object obj10;
					object obj11;
					string text2;
					object obj3;
					string text;
					object obj;
					switch (num)
					{
					case 2:
						obj10 = obj9;
						obj11 = obj8;
						text2 = "NONE";
						goto IL_0108;
					case 6:
						obj3 = obj2;
						text = "OneShot";
						goto IL_00dd;
					case 7:
						obj10 = obj9;
						obj11 = obj8;
						text2 = ((UnityEngine.Object)(((UnityEngine.Component)(particles)).gameObject)).name;
						goto IL_0108;
					case 3:
						obj3 = obj2;
						text = "Looping";
						goto IL_00dd;
					case 0:
					{
						object obj6 = obj5;
						object obj7 = obj4;
						if (!(UnityEngine.Object)(particles))
						{
							obj8 = obj7;
							obj9 = obj6;
							num = 2;
						}
						else
						{
							obj8 = obj7;
							obj9 = obj6;
							num = 7;
						}
						break;
					}
					case 4:
						obj = obj2;
						if (!((SampleParticleSystem)(this)).loop)
						{
							goto IL_00c5;
						}
						obj2 = obj;
						num = 3;
						break;
					default:
						obj = "Particles ({0})\n{1}";
						if ((UnityEngine.Object)(particles))
						{
							obj2 = obj;
							num = 4;
							break;
						}
						goto IL_00c5;
					case 1:
						{
							return string.Format((string)format, arg, arg2);
						}
						IL_00c5:
						obj2 = obj;
						num = 6;
						break;
						IL_00dd:
						obj4 = text;
						obj5 = obj3;
						num = 0;
						break;
						IL_0108:
						arg2 = text2;
						arg = obj11;
						format = obj10;
						num = 1;
						break;
					}
				}
			}
		}

		public override bool isValid => (UnityEngine.Object)(particles) != (UnityEngine.Object)(null);

		public override float length
		{
			get
			{
								goto __obf_state_524_default;
				__obf_state_524_3:
					if (!((SampleParticleSystem)(this)).loop)
					{
						goto __obf_state_524_0;
					}
					goto IL_0072;
				__obf_state_524_0:
					return ((SampleParticleSystem)(this)).duration + ((SampleParticleSystem)(this)).startLifetime;
				__obf_state_524_default:
					if (!(UnityEngine.Object)(particles) == (UnityEngine.Object)(null))
					{
						goto __obf_state_524_3;
					}
					goto IL_0072;
				__obf_state_524_2:
					{
						return _length;
					}
				IL_0072:
					goto __obf_state_524_2;


			}
			set
			{
				_length = value;
			}
		}

		public override float blendOut
		{
			get
			{
								goto __obf_state_525_default;
				__obf_state_525_default:
					if (((Slate.ActionClip)(this)).isValid)
					{
						goto __obf_state_525_0;
					}
					goto IL_001a;
				__obf_state_525_0:
					if (!((SampleParticleSystem)(this)).loop)
					{
						goto __obf_state_525_1;
					}
					goto IL_001a;
				__obf_state_525_1:
					{
						return ((SampleParticleSystem)(this)).startLifetime;
					}
				IL_001a:
					return 1657413863;


			}
		}

		private new unsafe bool loop
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
					{
						ParticleSystem.MainModule mainModule = ((ParticleSystem)(particles)).main;
						return ((ParticleSystem.MainModule*)((nint)(&mainModule)))->loop;
					}
					default:
						num = ((UnityEngine.Object)(particles) != (UnityEngine.Object)(null) ? 2 : 1);
						break;
					case 1:
						return (byte)(0) != 0;
					}
				}
			}
		}

		private unsafe float duration
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(particles) != (UnityEngine.Object)(null))
						{
							return 1913848805;
						}
						break;
					case 0:
					{
						ParticleSystem.MainModule mainModule = ((ParticleSystem)(particles)).main;
						return ((ParticleSystem.MainModule*)((nint)(&mainModule)))->duration;
					}
					}
					num = 0;
				}
			}
		}

		private unsafe float startLifetime
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(particles) != (UnityEngine.Object)(null))
						{
							return 1913848805;
						}
						break;
					case 1:
					{
						ParticleSystem.MainModule mainModule = ((ParticleSystem)(particles)).main;
						return ((ParticleSystem.MainModule*)((nint)(&mainModule)))->startLifetimeMultiplier;
					}
					}
					num = 1;
				}
			}
		}

		protected override void OnEnter()
		{
			((SampleParticleSystem)(this)).Play();
		}

		protected override void OnReverseEnter()
		{
			((SampleParticleSystem)(this)).Play();
		}

		protected override void OnExit()
		{
			((SampleParticleSystem)(this)).Stop();
		}

		protected override void OnReverse()
		{
			((SampleParticleSystem)(this)).Stop();
		}

		protected unsafe override void OnRootEnabled()
		{
			em = ((ParticleSystem)(particles)).emission;
			((ParticleSystem.EmissionModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref em)))->enabled = (((byte)(0))) != 0;
			((ParticleSystem)(particles)).Stop();
		}

		protected unsafe override void OnRootDisabled()
		{
			em = ((ParticleSystem)(particles)).emission;
			((ParticleSystem.EmissionModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref em)))->enabled = (((byte)(1))) != 0;
		}

		private unsafe void Play()
		{
						goto __obf_state_526_default;
			__obf_state_526_default:
				if (!((ParticleSystem)(particles)).isPlaying)
				{
					goto __obf_state_526_0;
				}
				goto IL_001a;
			__obf_state_526_0:
				((ParticleSystem)(particles)).useAutoRandomSeed = (((byte)(0))) != 0;
				goto IL_001a;
			__obf_state_526_2:
				{
					em = ((ParticleSystem)(particles)).emission;
					((ParticleSystem.EmissionModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref em)))->enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((ParticleSystem)(particles)).Play();
					return;
				}
			IL_001a:
				goto __obf_state_526_2;


		}

		protected unsafe override void OnUpdate(float time)
		{
						goto __obf_state_527_default;
			__obf_state_527_1:
				((ParticleSystem.EmissionModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref em)))->enabled = (((time < ((Slate.ActionClip)(this)).length) ? ((byte)1) : ((byte)0))) != 0;
				if (simulationSync)
				{
					goto __obf_state_527_2;
				}
				return;
			__obf_state_527_default:
				if (!Application.isPlaying)
				{
					goto __obf_state_527_1;
				}
				return;
			__obf_state_527_2:
				((ParticleSystem)(particles)).Simulate((time));
				return;


		}

		private unsafe void Stop()
		{
			((ParticleSystem.EmissionModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref em)))->enabled = (((byte)(0))) != 0;
			((ParticleSystem)(particles)).Stop();
		}
	}
}
