namespace VGame.FunctionView
{
	[FriendOf(typeof(LightGOCollectorComponent))]
	public static class LightGOCollectorComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_LightGOCollectorComponent_AwakeSystem : AwakeSystem<LightGOCollectorComponent>
		{
			protected override void Awake(LightGOCollectorComponent self)
			{
				LightGOCollectorComponentSystem.Awake((LightGOCollectorComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_LightGOCollectorComponent_UpdateSystem : UpdateSystem<LightGOCollectorComponent>
		{
			protected override void Update(LightGOCollectorComponent self)
			{
				LightGOCollectorComponentSystem.Update((LightGOCollectorComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_LightGOCollectorComponent_DestroySystem : DestroySystem<LightGOCollectorComponent>
		{
			protected override void Destroy(LightGOCollectorComponent self)
			{
				LightGOCollectorComponentSystem.Destroy((LightGOCollectorComponent)(self));
			}
		}

		private const float HandoverSeconds = 0.1f;

		[EntitySystem]
		private static void Awake(this LightGOCollectorComponent self)
		{
			self.ModelReadyEventType = typeof(Evt_AfterGameObjectCreate);
		}

		[EntitySystem]
		private static void Update(this LightGOCollectorComponent self)
		{
			int num3 = default;
			List<HandoverLightGo> handoverLightGOs = default;
			HandoverLightGo handoverLightGo = default;
			float num2 = default;
						goto __obf_state_361_default;
			__obf_state_361_4:
				if (num3 < 0)
				{
					return;
				}
				goto __obf_state_361_2;
			__obf_state_361_5:
				handoverLightGOs.RemoveAt(num3);
				LightGOCollectorComponentSystem.ReturnLightGo((GameObject)(handoverLightGo.Go));
				goto IL_00d8;
			__obf_state_361_2:
				handoverLightGo = handoverLightGOs[num3];
				if ((UnityEngine.Object)(handoverLightGo.Go) != (UnityEngine.Object)(null))
				{
					goto __obf_state_361_3;
				}
				goto IL_0097;
			__obf_state_361_1:
				num3 -= 1;
				goto IL_008b;
			__obf_state_361_3:
				if (!(num2 - handoverLightGo.ParkTime < 1657413863))
				{
					goto IL_0097;
				}
				goto IL_00d8;
			__obf_state_361_default:
				handoverLightGOs = self.HandoverLightGOs;
				if (handoverLightGOs.Count == 0)
				{
					return;
				}
				goto __obf_state_361_0;
			__obf_state_361_0:
				{
					num2 = Time.unscaledTime;
					num3 = handoverLightGOs.Count - (1);
					goto IL_008b;
				}
			IL_00d8:
				goto __obf_state_361_1;
			IL_008b:
				goto __obf_state_361_4;
			IL_0097:
				goto __obf_state_361_5;


		}

		[EntitySystem]
		private static void Destroy(this LightGOCollectorComponent self)
		{
			((LightGOCollectorComponent)(self)).ClearPendingLights();
			LightGOCollectorComponentSystem.ReleaseHandoverLightGo((LightGOCollectorComponent)(self));
		}

		public static void ClearLightGo(this LightGOCollectorComponent self)
		{
			switch (0)
			{
			}
			((LightGOCollectorComponent)(self)).ClearPendingLights();
			List<HandoverLightGo>.Enumerator enumerator = self.RecordLightGOs.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0074:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0039;
							}
							num = 1;
							continue;
						}
						LightGOCollectorComponentSystem.ReturnLightGo((GameObject)(enumerator.Current.Go));
						goto IL_0074;
						continue;
						end_IL_0039:
						break;
					}
					break;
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
			switch (0)
			{
			}
			self.RecordLightGOs.Clear();
			LightGOCollectorComponentSystem.ReleaseHandoverLightGo((LightGOCollectorComponent)(self));
		}

		public static void HandOverRecordedLightGo(this LightGOCollectorComponent self)
		{
			switch (0)
			{
			}
			List<HandoverLightGo>.Enumerator enumerator = self.RecordLightGOs.GetEnumerator();
			try
			{
				HandoverLightGo current = default;
				while (true)
				{
					IL_0083:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_002e;
							}
							num = 2;
							continue;
						case 0:
							((LightGOCollectorComponent)(self)).ParkLightGo((string)(current.PrefabPath), (GameObject)(current.Go));
							break;
						default:
							current = enumerator.Current;
							if ((UnityEngine.Object)(current.Go) != (UnityEngine.Object)(null))
							{
								num = 0;
								continue;
							}
							break;
						}
						goto IL_0083;
						continue;
						end_IL_002e:
						break;
					}
					break;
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
			switch (0)
			{
			}
			self.RecordLightGOs.Clear();
		}

		private static void ReleaseHandoverLightGo(this LightGOCollectorComponent self)
		{
			switch (0)
			{
			}
			List<HandoverLightGo>.Enumerator enumerator = self.HandoverLightGOs.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0061:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_002e;
							}
							num = 0;
							continue;
						}
						LightGOCollectorComponentSystem.ReturnLightGo((GameObject)(enumerator.Current.Go));
						goto IL_0061;
						continue;
						end_IL_002e:
						break;
					}
					break;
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
			switch (0)
			{
			}
			self.HandoverLightGOs.Clear();
		}

		private static void ReturnLightGo(GameObject go)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(go) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((GameObject)(go)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					GameObjectPoolHelper.ReturnObjectToPool((GameObject)(go), (((byte)(1))) != 0);
					return;
				}
				num = 0;
			}
		}
	}
}
