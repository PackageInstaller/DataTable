namespace VGame.SGSR2
{
	public sealed class SGSR2CSHistoryManager
	{
		public sealed class State
		{
			public RTHandle previous;

			public RTHandle output;

			public RTHandle locks;

			public Vector2Int resolution;

			public Matrix4x4 previousViewProjection = Matrix4x4.zero;

			public bool needsReset = true;

			public bool newLocksNeedsReset = true;

			public bool pixelLockWasEnabled;

			public int lastFrame;

			internal void Touch()
			{
				lastFrame = Time.frameCount;
			}
		}

		private readonly Dictionary<int, State> states = new Dictionary<int, State>();

		public State GetOrCreate(Camera camera, Vector2Int resolution)
		{
			int instanceID = camera.GetInstanceID();
			CollectExpired(instanceID);
			if (!states.TryGetValue(instanceID, out var value))
			{
				value = new State();
				states.Add(instanceID, value);
			}
			if (!IsUsable(value.previous) || !IsUsable(value.output) || !IsUsable(value.locks) || value.resolution != resolution)
			{
				Release(value);
				value.resolution = resolution;
				value.previous = Allocate(resolution, GraphicsFormat.R16G16B16A16_SFloat, "SGSR2CS_PreviousHistory");
				value.output = Allocate(resolution, GraphicsFormat.R16G16B16A16_SFloat, "SGSR2CS_HistoryOutput");
				value.locks = Allocate(resolution, GetLockFormat(), "SGSR2CS_NewLocks");
				value.previousViewProjection = Matrix4x4.zero;
				value.needsReset = true;
				value.newLocksNeedsReset = true;
			}
			value.Touch();
			return value;
		}

		public void Swap(Camera camera)
		{
			if (states.TryGetValue(camera.GetInstanceID(), out var value))
			{
				RTHandle previous = value.previous;
				value.previous = value.output;
				value.output = previous;
				value.needsReset = false;
			}
		}

		public void MarkReset(Camera camera)
		{
			if (states.TryGetValue(camera.GetInstanceID(), out var value))
			{
				value.needsReset = true;
				value.newLocksNeedsReset = true;
			}
		}

		private void CollectExpired(int activeCameraId)
		{
			List<int> list = null;
			foreach (KeyValuePair<int, State> state in states)
			{
				if (state.Key != activeCameraId && Time.frameCount - state.Value.lastFrame > 400)
				{
					if (list == null)
					{
						list = new List<int>();
					}
					list.Add(state.Key);
				}
			}
			if (list == null)
			{
				return;
			}
			foreach (int item in list)
			{
				Release(states[item]);
				states.Remove(item);
			}
		}

		public void Dispose()
		{
			foreach (State value in states.Values)
			{
				Release(value);
			}
			states.Clear();
		}

		private static bool IsUsable(RTHandle handle)
		{
			if (handle != null && handle.rt != null)
			{
				return handle.rt.IsCreated();
			}
			return false;
		}

		private static RTHandle Allocate(Vector2Int resolution, GraphicsFormat format, string name)
		{
			return RTHandles.Alloc(resolution.x, resolution.y, TextureWrapMode.Clamp, TextureWrapMode.Clamp, TextureWrapMode.Repeat, 1, DepthBits.None, format, FilterMode.Bilinear, TextureDimension.Tex2D, enableRandomWrite: true, useMipMap: false, autoGenerateMips: true, isShadowMap: false, 1, 0f, MSAASamples.None, bindTextureMS: false, useDynamicScale: false, RenderTextureMemoryless.None, VRTextureUsage.None, name);
		}

		private static GraphicsFormat GetLockFormat()
		{
			if (!SystemInfo.IsFormatSupported(GraphicsFormat.R16_SFloat, FormatUsage.LoadStore))
			{
				return GraphicsFormat.R32_SFloat;
			}
			return GraphicsFormat.R16_SFloat;
		}

		private static void Release(State state)
		{
			if (state.previous != null)
			{
				RTHandles.Release(state.previous);
				state.previous = null;
			}
			if (state.output != null)
			{
				RTHandles.Release(state.output);
				state.output = null;
			}
			if (state.locks != null)
			{
				RTHandles.Release(state.locks);
				state.locks = null;
			}
		}
	}
}
