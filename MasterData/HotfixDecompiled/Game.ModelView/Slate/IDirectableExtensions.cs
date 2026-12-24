namespace Slate
{
	public static class IDirectableExtensions
	{
		public static float GetLength(this IDirectable directable)
		{
			return ((Slate.IDirectable)(directable)).endTime - ((Slate.IDirectable)(directable)).startTime;
		}

		public static float RootTimeToLocalTime(this IDirectable directable)
		{
			return ((Slate.IDirectable)(directable)).ToLocalTime((((Slate.IDirector)(((Slate.IDirectable)(directable)).root)).currentTime));
		}

		public static float RootTimeToLocalTimeUnclamped(this IDirectable directable)
		{
			return ((Slate.IDirectable)(directable)).ToLocalTimeUnclamped((((Slate.IDirector)(((Slate.IDirectable)(directable)).root)).currentTime));
		}

		public static bool IsRootTimeWithinClip(this IDirectable directable)
		{
			return ((Slate.IDirectable)(directable)).IsTimeWithinClip((((Slate.IDirector)(((Slate.IDirectable)(directable)).root)).currentTime));
		}

		public static float ToLocalTime(this IDirectable directable, float time)
		{
			return Mathf.Clamp((time - ((Slate.IDirectable)(directable)).startTime), (0f), (((Slate.IDirectable)(directable)).GetLength()));
		}

		public static float ToLocalTimeUnclamped(this IDirectable directable, float time)
		{
			return time - ((Slate.IDirectable)(directable)).startTime;
		}

		public static bool IsTimeWithinClip(this IDirectable directable, float time)
		{
			if (time >= ((Slate.IDirectable)(directable)).startTime && time <= ((Slate.IDirectable)(directable)).endTime)
			{
				return time > 0f;
			}
			return false;
		}

		public static bool CanCrossBlend(this IDirectable directable, IDirectable other)
		{
			if (directable == null || other == null)
			{
				return false;
			}
			if (!((Slate.IDirectable)(directable)).canCrossBlend && !((Slate.IDirectable)(other)).canCrossBlend)
			{
				return false;
			}
			if (directable.GetType() == other.GetType())
			{
				return true;
			}
			if (directable is IStoryFlowBlendableTimelineClip && other is IStoryFlowBlendableTimelineClip && ((Slate.IDirectable)(directable)).parent == ((Slate.IDirectable)(other)).parent)
			{
				return true;
			}
			return false;
		}

		public static bool CanBlendIn(this IDirectable directable)
		{
			PropertyInfo property = directable.GetType().GetProperty("blendIn", BindingFlags.Instance | BindingFlags.Public);
			if (property != null && property.CanWrite && ((Slate.IDirectable)(directable)).blendIn != -1f)
			{
				return property.DeclaringType != typeof(ActionClip);
			}
			return false;
		}

		public static bool CanBlendOut(this IDirectable directable)
		{
			PropertyInfo property = directable.GetType().GetProperty("blendOut", BindingFlags.Instance | BindingFlags.Public);
			if (property != null && property.CanWrite && ((Slate.IDirectable)(directable)).blendOut != -1f)
			{
				return property.DeclaringType != typeof(ActionClip);
			}
			return false;
		}

		public static bool CanScale(this IDirectable directable)
		{
			PropertyInfo property = directable.GetType().GetProperty("length", BindingFlags.Instance | BindingFlags.Public);
			if (property != null && property.CanWrite)
			{
				return property.DeclaringType != typeof(ActionClip);
			}
			return false;
		}

		public static bool WithinBufferTriggerRange(this IDirectable directable, float time, float previousTime, bool bypass = false)
		{
			if (((Slate.IDirector)(((Slate.IDirectable)(directable)).root)).isReSampleFrame)
			{
				return false;
			}
			return (time - previousTime <= 0.1f * ((Slate.IDirector)(((Slate.IDirectable)(directable)).root)).playbackSpeed) | bypass;
		}

		public static IDirectable FindChild(this IDirectable directable, string name)
		{
			if (((Slate.IDirectable)(directable)).children == null)
			{
				return null;
			}
			return ((IEnumerable<Slate.IDirectable>)(((Slate.IDirectable)(directable)).children)).FirstOrDefault((Func<Slate.IDirectable, bool>)((Func<IDirectable, bool>)((IDirectable d) => ((Slate.IDirectable)(d)).name.ToLower() == name.ToLower())));
		}

		public static T GetPreviousSibling<T>(this IDirectable directable) where T : IDirectable
		{
			return (T)((Slate.IDirectable)(directable)).GetPreviousSibling();
		}

		public static IDirectable GetPreviousSibling(this IDirectable directable)
		{
			if (((Slate.IDirectable)(directable)).parent != null)
			{
				return ((IEnumerable<Slate.IDirectable>)(((Slate.IDirectable)(((Slate.IDirectable)(directable)).parent)).children)).LastOrDefault((Func<Slate.IDirectable, bool>)((Func<IDirectable, bool>)((IDirectable d) =>
				{
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 1:
							return ((Slate.IDirectable)(d)).startTime < ((Slate.IDirectable)(directable)).startTime;
						default:
							num = ((d != directable) ? 1 : 0);
							break;
						case 0:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
					}
				})));
			}
			return null;
		}

		public static T GetNextSibling<T>(this IDirectable directable) where T : IDirectable
		{
			return (T)((Slate.IDirectable)(directable)).GetNextSibling();
		}

		public static IDirectable GetNextSibling(this IDirectable directable)
		{
			if (((Slate.IDirectable)(directable)).parent != null)
			{
				return ((IEnumerable<Slate.IDirectable>)(((Slate.IDirectable)(((Slate.IDirectable)(directable)).parent)).children)).FirstOrDefault((Func<Slate.IDirectable, bool>)((Func<IDirectable, bool>)((IDirectable d) =>
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							num = ((d == directable) ? 1 : 2);
							break;
						case 2:
							return ((Slate.IDirectable)(d)).startTime > ((Slate.IDirectable)(directable)).startTime;
						case 1:
							return (byte)(0) != 0;
						}
					}
				})));
			}
			return null;
		}

		public static T GetFirstParentOfType<T>(this IDirectable directable) where T : IDirectable
		{
			for (IDirectable directable2 = ((Slate.IDirectable)(directable)).parent; directable2 != null; directable2 = ((Slate.IDirectable)(directable2)).parent)
			{
				if (directable2 is T)
				{
					return (T)directable2;
				}
			}
			return default;
		}

		public static float GetWeight(this IDirectable directable)
		{
			return ((Slate.IDirectable)(directable)).GetWeight((((Slate.IDirectable)(directable)).RootTimeToLocalTime()));
		}

		public static float GetWeight(this IDirectable directable, float time)
		{
			return ((Slate.IDirectable)(directable)).GetWeight((time), (((Slate.IDirectable)(directable)).blendIn), (((Slate.IDirectable)(directable)).blendOut));
		}

		public static float GetWeight(this IDirectable directable, float time, float blendInOut)
		{
			return ((Slate.IDirectable)(directable)).GetWeight((time), (blendInOut), (blendInOut));
		}

		public static float GetWeight(this IDirectable directable, float time, float blendIn, float blendOut)
		{
			float num = ((Slate.IDirectable)(directable)).GetLength();
			if (time <= 0f)
			{
				return (blendIn <= 0f) ? 1 : 0;
			}
			if (time >= num)
			{
				return (blendOut <= 0f) ? 1 : 0;
			}
			if (time < blendIn)
			{
				return time / blendIn;
			}
			if (time > num - blendOut)
			{
				return (num - time) / blendOut;
			}
			return 1f;
		}

		public static Transform GetSpaceTransform(this IDirectable directable, TransformSpace space, GameObject actorOverride = null)
		{
			if (space == TransformSpace.CutsceneSpace)
			{
				IDirector director = ((Slate.IDirectable)(directable)).root;
				if (director == null)
				{
					return null;
				}
				GameObject gameObject = ((Slate.IDirector)(director)).context;
				if ((object)gameObject == null)
				{
					return null;
				}
				return ((GameObject)(gameObject)).transform;
			}
			GameObject gameObject2 = ((UnityEngine.Object)(actorOverride) != (UnityEngine.Object)(null) ? actorOverride : ((Slate.IDirectable)(directable)).actor);
			if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
			{
				switch (space)
				{
				case TransformSpace.ActorSpace:
					if (!(UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
					{
						return null;
					}
					return ((GameObject)(gameObject2)).transform;
				case TransformSpace.ParentSpace:
					if (!(UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
					{
						return null;
					}
					return ((Transform)(((GameObject)(gameObject2)).transform)).parent;
				}
			}
			return null;
		}

		public static Vector3 TransformPosition(this IDirectable directable, Vector3 point, TransformSpace space)
		{
			Transform transform = ((Slate.IDirectable)(directable)).GetSpaceTransform((Slate.TransformSpace)((int)space), (GameObject)(null));
			if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
			{
				return point;
			}
			return ((Transform)(transform)).TransformPoint((point));
		}

		public static Vector3 InverseTransformPosition(this IDirectable directable, Vector3 point, TransformSpace space)
		{
			Transform transform = ((Slate.IDirectable)(directable)).GetSpaceTransform((Slate.TransformSpace)((int)space), (GameObject)(null));
			if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
			{
				return point;
			}
			return ((Transform)(transform)).InverseTransformPoint((point));
		}

		public static Quaternion TransformRotation(this IDirectable directable, Vector3 euler, TransformSpace space)
		{
			Transform transform = ((Slate.IDirectable)(directable)).GetSpaceTransform((Slate.TransformSpace)((int)space), (GameObject)(null));
			if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
			{
				return (((Transform)(transform)).rotation) * (Quaternion.Euler((euler)));
			}
			return Quaternion.Euler((euler));
		}

		public unsafe static Vector3 InverseTransformRotation(this IDirectable directable, Quaternion rot, TransformSpace space)
		{
			Transform transform = ((Slate.IDirectable)(directable)).GetSpaceTransform((Slate.TransformSpace)((int)space), (GameObject)(null));
			if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
			{
				Quaternion quaternion = (Quaternion.Inverse((((Transform)(transform)).rotation))) * (rot);
				return ((Quaternion*)((nint)(&quaternion)))->eulerAngles;
			}
			return ((Quaternion*)((nint)(&rot)))->eulerAngles;
		}

		public static Vector3 ActorPositionInSpace(this IDirectable directable, TransformSpace space)
		{
			if (!(UnityEngine.Object)(((Slate.IDirectable)(directable)).actor) != (UnityEngine.Object)(null))
			{
				return ((Transform)(((GameObject)(((Slate.IDirector)(((Slate.IDirectable)(directable)).root)).context)).transform)).position;
			}
			return ((Slate.IDirectable)(directable)).InverseTransformPosition((((Transform)(((GameObject)(((Slate.IDirectable)(directable)).actor)).transform)).position), (Slate.TransformSpace)((int)space));
		}

		public static float GetPreviousLoopLocalTime(this ISubClipContainable clip)
		{
			float num = ((Slate.IDirectable)(clip)).GetLength();
			float num2 = ((ISubClipContainable)(clip)).subClipLength / ((ISubClipContainable)(clip)).subClipSpeed;
			if (num > num2)
			{
				float num3 = (num - ((ISubClipContainable)(clip)).subClipOffset) % num2;
				bool flag = Mathf.Abs((num3)) < 0.01f;
				return num - (flag ? num2 : num3);
			}
			return num;
		}

		public static float GetNextLoopLocalTime(this ISubClipContainable clip)
		{
			float num = ((Slate.IDirectable)(clip)).GetLength();
			float num2 = ((ISubClipContainable)(clip)).subClipLength / ((ISubClipContainable)(clip)).subClipSpeed;
			float num3 = (num - ((ISubClipContainable)(clip)).subClipOffset) % num2;
			return num + ((Mathf.Abs((num3)) < 0.01f || Mathf.Abs((num2 - num3)) < 0.01f) ? num2 : (num2 - num3));
		}

		public static AnimationCurve[] GetCurvesAll(this IKeyable keyable)
		{
			if (((Slate.IKeyable)(keyable)).animationData != null && ((Slate.AnimationDataCollection)(((Slate.IKeyable)(keyable)).animationData)).isValid)
			{
				return ((Slate.AnimationDataCollection)(((Slate.IKeyable)(keyable)).animationData)).GetCurvesAll();
			}
			return new AnimationCurve[0];
		}
	}
}
