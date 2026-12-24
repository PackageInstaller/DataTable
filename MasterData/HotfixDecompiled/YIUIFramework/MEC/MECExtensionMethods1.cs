namespace MEC
{
	public static class MECExtensionMethods1
	{
		[IDTag(0)]
		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine)
		{
			if (WrappersManagerImpl.IsPatched(533))
			{
				return WrappersManagerImpl.GetPatch(533).__Gen_Wrap_65(coroutine);
			}
			return Timing.RunCoroutine(coroutine);
		}

		[IDTag(1)]
		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, GameObject gameObj)
		{
			if (WrappersManagerImpl.IsPatched(534))
			{
				return WrappersManagerImpl.GetPatch(534).__Gen_Wrap_66(coroutine, gameObj);
			}
			return Timing.RunCoroutine(coroutine, gameObj);
		}

		[IDTag(2)]
		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, int layer)
		{
			if (WrappersManagerImpl.IsPatched(535))
			{
				return WrappersManagerImpl.GetPatch(535).__Gen_Wrap_67(coroutine, layer);
			}
			return Timing.RunCoroutine(coroutine, layer);
		}

		[IDTag(3)]
		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, string tag)
		{
			if (WrappersManagerImpl.IsPatched(536))
			{
				return WrappersManagerImpl.GetPatch(536).__Gen_Wrap_66(coroutine, tag);
			}
			return Timing.RunCoroutine(coroutine, tag);
		}

		[IDTag(4)]
		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, GameObject gameObj, string tag)
		{
			if (WrappersManagerImpl.IsPatched(537))
			{
				return WrappersManagerImpl.GetPatch(537).__Gen_Wrap_68(coroutine, gameObj, tag);
			}
			return Timing.RunCoroutine(coroutine, gameObj, tag);
		}

		[IDTag(5)]
		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, int layer, string tag)
		{
			if (WrappersManagerImpl.IsPatched(538))
			{
				return WrappersManagerImpl.GetPatch(538).__Gen_Wrap_69(coroutine, layer, tag);
			}
			return Timing.RunCoroutine(coroutine, layer, tag);
		}

		[IDTag(6)]
		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, Segment segment)
		{
			if (WrappersManagerImpl.IsPatched(539))
			{
				return WrappersManagerImpl.GetPatch(539).__Gen_Wrap_70(coroutine, segment);
			}
			return Timing.RunCoroutine(coroutine, segment);
		}

		[IDTag(7)]
		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, Segment segment, GameObject gameObj)
		{
			if (WrappersManagerImpl.IsPatched(540))
			{
				return WrappersManagerImpl.GetPatch(540).__Gen_Wrap_71(coroutine, segment, gameObj);
			}
			return Timing.RunCoroutine(coroutine, segment, gameObj);
		}

		[IDTag(8)]
		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, Segment segment, int layer)
		{
			if (WrappersManagerImpl.IsPatched(541))
			{
				return WrappersManagerImpl.GetPatch(541).__Gen_Wrap_72(coroutine, segment, layer);
			}
			return Timing.RunCoroutine(coroutine, segment, layer);
		}

		[IDTag(9)]
		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, Segment segment, string tag)
		{
			if (WrappersManagerImpl.IsPatched(542))
			{
				return WrappersManagerImpl.GetPatch(542).__Gen_Wrap_71(coroutine, segment, tag);
			}
			return Timing.RunCoroutine(coroutine, segment, tag);
		}

		[IDTag(10)]
		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, Segment segment, GameObject gameObj, string tag)
		{
			if (WrappersManagerImpl.IsPatched(543))
			{
				return WrappersManagerImpl.GetPatch(543).__Gen_Wrap_73(coroutine, segment, gameObj, tag);
			}
			return Timing.RunCoroutine(coroutine, segment, gameObj, tag);
		}

		[IDTag(11)]
		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, Segment segment, int layer, string tag)
		{
			if (WrappersManagerImpl.IsPatched(544))
			{
				return WrappersManagerImpl.GetPatch(544).__Gen_Wrap_74(coroutine, segment, layer, tag);
			}
			return Timing.RunCoroutine(coroutine, segment, layer, tag);
		}

		[IDTag(0)]
		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, CoroutineHandle handle, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(545))
			{
				return WrappersManagerImpl.GetPatch(545).__Gen_Wrap_83(coroutine, handle, behaviorOnCollision);
			}
			return Timing.RunCoroutineSingleton(coroutine, handle, behaviorOnCollision);
		}

		[IDTag(1)]
		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, GameObject gameObj, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(546))
			{
				return WrappersManagerImpl.GetPatch(546).__Gen_Wrap_87(coroutine, gameObj, behaviorOnCollision);
			}
			if (!(gameObj == null))
			{
				return Timing.RunCoroutineSingleton(coroutine, gameObj.GetInstanceID(), behaviorOnCollision);
			}
			return Timing.RunCoroutine(coroutine);
		}

		[IDTag(2)]
		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, int layer, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(547))
			{
				return WrappersManagerImpl.GetPatch(547).__Gen_Wrap_86(coroutine, layer, behaviorOnCollision);
			}
			return Timing.RunCoroutineSingleton(coroutine, layer, behaviorOnCollision);
		}

		[IDTag(3)]
		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(548))
			{
				return WrappersManagerImpl.GetPatch(548).__Gen_Wrap_87(coroutine, tag, behaviorOnCollision);
			}
			return Timing.RunCoroutineSingleton(coroutine, tag, behaviorOnCollision);
		}

		[IDTag(4)]
		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, GameObject gameObj, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(549))
			{
				return WrappersManagerImpl.GetPatch(549).__Gen_Wrap_64(coroutine, gameObj, tag, behaviorOnCollision);
			}
			if (!(gameObj == null))
			{
				return Timing.RunCoroutineSingleton(coroutine, gameObj.GetInstanceID(), tag, behaviorOnCollision);
			}
			return Timing.RunCoroutineSingleton(coroutine, tag, behaviorOnCollision);
		}

		[IDTag(5)]
		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, int layer, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(550))
			{
				return WrappersManagerImpl.GetPatch(550).__Gen_Wrap_91(coroutine, layer, tag, behaviorOnCollision);
			}
			return Timing.RunCoroutineSingleton(coroutine, layer, tag, behaviorOnCollision);
		}

		[IDTag(6)]
		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, CoroutineHandle handle, Segment segment, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(551))
			{
				return WrappersManagerImpl.GetPatch(551).__Gen_Wrap_92(coroutine, handle, segment, behaviorOnCollision);
			}
			return Timing.RunCoroutineSingleton(coroutine, handle, segment, behaviorOnCollision);
		}

		[IDTag(7)]
		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, Segment segment, GameObject gameObj, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(552))
			{
				return WrappersManagerImpl.GetPatch(552).__Gen_Wrap_94(coroutine, segment, gameObj, behaviorOnCollision);
			}
			if (!(gameObj == null))
			{
				return Timing.RunCoroutineSingleton(coroutine, segment, gameObj.GetInstanceID(), behaviorOnCollision);
			}
			return Timing.RunCoroutine(coroutine, segment);
		}

		[IDTag(8)]
		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, Segment segment, int layer, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(553))
			{
				return WrappersManagerImpl.GetPatch(553).__Gen_Wrap_93(coroutine, segment, layer, behaviorOnCollision);
			}
			return Timing.RunCoroutineSingleton(coroutine, segment, layer, behaviorOnCollision);
		}

		[IDTag(9)]
		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, Segment segment, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(554))
			{
				return WrappersManagerImpl.GetPatch(554).__Gen_Wrap_94(coroutine, segment, tag, behaviorOnCollision);
			}
			return Timing.RunCoroutineSingleton(coroutine, segment, tag, behaviorOnCollision);
		}

		[IDTag(10)]
		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, Segment segment, GameObject gameObj, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(555))
			{
				return WrappersManagerImpl.GetPatch(555).__Gen_Wrap_96(coroutine, segment, gameObj, tag, behaviorOnCollision);
			}
			if (!(gameObj == null))
			{
				return Timing.RunCoroutineSingleton(coroutine, segment, gameObj.GetInstanceID(), tag, behaviorOnCollision);
			}
			return Timing.RunCoroutineSingleton(coroutine, segment, tag, behaviorOnCollision);
		}

		[IDTag(11)]
		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, Segment segment, int layer, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (WrappersManagerImpl.IsPatched(556))
			{
				return WrappersManagerImpl.GetPatch(556).__Gen_Wrap_95(coroutine, segment, layer, tag, behaviorOnCollision);
			}
			return Timing.RunCoroutineSingleton(coroutine, segment, layer, tag, behaviorOnCollision);
		}

		[IDTag(0)]
		public static float WaitUntilDone(this IEnumerator<float> newCoroutine)
		{
			if (WrappersManagerImpl.IsPatched(557))
			{
				return WrappersManagerImpl.GetPatch(557).__Gen_Wrap_15(newCoroutine);
			}
			return Timing.WaitUntilDone(newCoroutine);
		}

		[IDTag(1)]
		public static float WaitUntilDone(this IEnumerator<float> newCoroutine, string tag)
		{
			if (WrappersManagerImpl.IsPatched(558))
			{
				return WrappersManagerImpl.GetPatch(558).__Gen_Wrap_115(newCoroutine, tag);
			}
			return Timing.WaitUntilDone(newCoroutine, tag);
		}

		[IDTag(2)]
		public static float WaitUntilDone(this IEnumerator<float> newCoroutine, int layer)
		{
			if (WrappersManagerImpl.IsPatched(559))
			{
				return WrappersManagerImpl.GetPatch(559).__Gen_Wrap_116(newCoroutine, layer);
			}
			return Timing.WaitUntilDone(newCoroutine, layer);
		}

		[IDTag(3)]
		public static float WaitUntilDone(this IEnumerator<float> newCoroutine, int layer, string tag)
		{
			if (WrappersManagerImpl.IsPatched(560))
			{
				return WrappersManagerImpl.GetPatch(560).__Gen_Wrap_117(newCoroutine, layer, tag);
			}
			return Timing.WaitUntilDone(newCoroutine, layer, tag);
		}

		[IDTag(4)]
		public static float WaitUntilDone(this IEnumerator<float> newCoroutine, Segment segment)
		{
			if (WrappersManagerImpl.IsPatched(561))
			{
				return WrappersManagerImpl.GetPatch(561).__Gen_Wrap_44(newCoroutine, segment);
			}
			return Timing.WaitUntilDone(newCoroutine, segment);
		}

		[IDTag(5)]
		public static float WaitUntilDone(this IEnumerator<float> newCoroutine, Segment segment, string tag)
		{
			if (WrappersManagerImpl.IsPatched(562))
			{
				return WrappersManagerImpl.GetPatch(562).__Gen_Wrap_118(newCoroutine, segment, tag);
			}
			return Timing.WaitUntilDone(newCoroutine, segment, tag);
		}

		[IDTag(6)]
		public static float WaitUntilDone(this IEnumerator<float> newCoroutine, Segment segment, int layer)
		{
			if (WrappersManagerImpl.IsPatched(563))
			{
				return WrappersManagerImpl.GetPatch(563).__Gen_Wrap_119(newCoroutine, segment, layer);
			}
			return Timing.WaitUntilDone(newCoroutine, segment, layer);
		}

		[IDTag(7)]
		public static float WaitUntilDone(this IEnumerator<float> newCoroutine, Segment segment, int layer, string tag)
		{
			if (WrappersManagerImpl.IsPatched(564))
			{
				return WrappersManagerImpl.GetPatch(564).__Gen_Wrap_120(newCoroutine, segment, layer, tag);
			}
			return Timing.WaitUntilDone(newCoroutine, segment, layer, tag);
		}
	}
}
