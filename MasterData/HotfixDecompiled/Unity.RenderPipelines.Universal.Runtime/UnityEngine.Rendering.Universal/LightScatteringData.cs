namespace UnityEngine.Rendering.Universal
{
	public struct LightScatteringData
	{
		public Vector4 Param0;

		public Vector4 Param1;

		public Vector4 Param2;

		public Vector4 Param3;

		public Vector4 Param4;

		public Vector4 Param5;

		public Vector4 Param6;

		public Vector4 Param7;

		public Vector4 Param8;

		public Vector4 Param9;

		public float Type
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2803))
				{
					return WrappersManagerImpl.GetPatch(2803).__Gen_Wrap_795(ref this);
				}
				return Param0.w;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2397))
				{
					WrappersManagerImpl.GetPatch(2397).__Gen_Wrap_790(ref this, value);
				}
				else
				{
					Param0.w = value;
				}
			}
		}

		public Vector3 Origin
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2804))
				{
					return WrappersManagerImpl.GetPatch(2804).__Gen_Wrap_900(ref this);
				}
				return new Vector3(Param0.x, Param0.y, Param0.z);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2408))
				{
					WrappersManagerImpl.GetPatch(2408).__Gen_Wrap_794(ref this, value);
					return;
				}
				Param0.x = value.x;
				Param0.y = value.y;
				Param0.z = value.z;
			}
		}

		public Vector3 Right
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2805))
				{
					return WrappersManagerImpl.GetPatch(2805).__Gen_Wrap_900(ref this);
				}
				return new Vector3(Param1.x, Param1.y, Param1.z);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2409))
				{
					WrappersManagerImpl.GetPatch(2409).__Gen_Wrap_794(ref this, value);
					return;
				}
				Param1.x = value.x;
				Param1.y = value.y;
				Param1.z = value.z;
			}
		}

		public Vector3 Up
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2806))
				{
					return WrappersManagerImpl.GetPatch(2806).__Gen_Wrap_900(ref this);
				}
				return new Vector3(Param2.x, Param2.y, Param2.z);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2410))
				{
					WrappersManagerImpl.GetPatch(2410).__Gen_Wrap_794(ref this, value);
					return;
				}
				Param2.x = value.x;
				Param2.y = value.y;
				Param2.z = value.z;
			}
		}

		public Vector3 Forward
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2807))
				{
					return WrappersManagerImpl.GetPatch(2807).__Gen_Wrap_900(ref this);
				}
				return new Vector3(Param3.x, Param3.y, Param3.z);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2411))
				{
					WrappersManagerImpl.GetPatch(2411).__Gen_Wrap_794(ref this, value);
					return;
				}
				Param3.x = value.x;
				Param3.y = value.y;
				Param3.z = value.z;
			}
		}

		public Vector3 BoundingOrigin
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2808))
				{
					return WrappersManagerImpl.GetPatch(2808).__Gen_Wrap_900(ref this);
				}
				return new Vector3(Param4.x, Param4.y, Param4.z);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2412))
				{
					WrappersManagerImpl.GetPatch(2412).__Gen_Wrap_794(ref this, value);
					return;
				}
				Param4.x = value.x;
				Param4.y = value.y;
				Param4.z = value.z;
			}
		}

		public float BoundingRadius
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2809))
				{
					return WrappersManagerImpl.GetPatch(2809).__Gen_Wrap_795(ref this);
				}
				return Param1.w;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2414))
				{
					WrappersManagerImpl.GetPatch(2414).__Gen_Wrap_790(ref this, value);
				}
				else
				{
					Param1.w = value;
				}
			}
		}

		public Color Color
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2403))
				{
					return WrappersManagerImpl.GetPatch(2403).__Gen_Wrap_792(ref this);
				}
				return new Color(Param5.x, Param5.y, Param5.z, Param5.w);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2398))
				{
					WrappersManagerImpl.GetPatch(2398).__Gen_Wrap_791(ref this, value);
					return;
				}
				Param5.x = value.r;
				Param5.y = value.g;
				Param5.z = value.b;
				Param5.w = value.a;
			}
		}

		public float Range
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2413))
				{
					return WrappersManagerImpl.GetPatch(2413).__Gen_Wrap_795(ref this);
				}
				return Param2.w;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2399))
				{
					WrappersManagerImpl.GetPatch(2399).__Gen_Wrap_790(ref this, value);
				}
				else
				{
					Param2.w = value;
				}
			}
		}

		public Vector2 Rect
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2810))
				{
					return WrappersManagerImpl.GetPatch(2810).__Gen_Wrap_901(ref this);
				}
				return new Vector2(Param6.x, Param6.y);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2415))
				{
					WrappersManagerImpl.GetPatch(2415).__Gen_Wrap_796(ref this, value);
					return;
				}
				Param6.x = value.x;
				Param6.y = value.y;
			}
		}

		public float ScatteringIntensity
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2811))
				{
					return WrappersManagerImpl.GetPatch(2811).__Gen_Wrap_795(ref this);
				}
				return Param6.z;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2401))
				{
					WrappersManagerImpl.GetPatch(2401).__Gen_Wrap_790(ref this, value);
				}
				else
				{
					Param6.z = value;
				}
			}
		}

		public float SpotEdgeSoften
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2812))
				{
					return WrappersManagerImpl.GetPatch(2812).__Gen_Wrap_795(ref this);
				}
				return Param6.w;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2402))
				{
					WrappersManagerImpl.GetPatch(2402).__Gen_Wrap_790(ref this, value);
				}
				else
				{
					Param6.w = value;
				}
			}
		}

		public Vector4 PrimaryAngle
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2813))
				{
					return WrappersManagerImpl.GetPatch(2813).__Gen_Wrap_902(ref this);
				}
				return Param7;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2406))
				{
					WrappersManagerImpl.GetPatch(2406).__Gen_Wrap_793(ref this, value);
				}
				else
				{
					Param7 = value;
				}
			}
		}

		public Vector4 SecondaryAngle
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2814))
				{
					return WrappersManagerImpl.GetPatch(2814).__Gen_Wrap_902(ref this);
				}
				return Param8;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2407))
				{
					WrappersManagerImpl.GetPatch(2407).__Gen_Wrap_793(ref this, value);
				}
				else
				{
					Param8 = value;
				}
			}
		}

		public float SecondaryEnergyModifier
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2815))
				{
					return WrappersManagerImpl.GetPatch(2815).__Gen_Wrap_795(ref this);
				}
				return Param3.w;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2816))
				{
					WrappersManagerImpl.GetPatch(2816).__Gen_Wrap_790(ref this, value);
				}
				else
				{
					Param3.w = value;
				}
			}
		}

		public float ScatteringCoe
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2817))
				{
					return WrappersManagerImpl.GetPatch(2817).__Gen_Wrap_795(ref this);
				}
				return Param4.w;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2400))
				{
					WrappersManagerImpl.GetPatch(2400).__Gen_Wrap_790(ref this, value);
				}
				else
				{
					Param4.w = value;
				}
			}
		}

		public Color EdgeColor
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2818))
				{
					return WrappersManagerImpl.GetPatch(2818).__Gen_Wrap_792(ref this);
				}
				return new Color(Param9.x, Param9.y, Param9.z, 1f);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2404))
				{
					WrappersManagerImpl.GetPatch(2404).__Gen_Wrap_791(ref this, value);
					return;
				}
				Param9.x = value.r;
				Param9.y = value.g;
				Param9.z = value.b;
			}
		}

		public float GradientPower
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2819))
				{
					return WrappersManagerImpl.GetPatch(2819).__Gen_Wrap_795(ref this);
				}
				return Param9.w;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2405))
				{
					WrappersManagerImpl.GetPatch(2405).__Gen_Wrap_790(ref this, value);
				}
				else
				{
					Param9.w = value;
				}
			}
		}
	}
}
