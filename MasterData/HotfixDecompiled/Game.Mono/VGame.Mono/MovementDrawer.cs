namespace VGame.Mono
{
	public class MovementDrawer
	{
		private RingBuffer<(Vector3, Quaternion)> rb;

		private static ProfilerMarker S_MovementDraw = new ProfilerMarker("MovementDraw");

		public MovementDrawer(int size)
		{
			rb = new RingBuffer<(Vector3, Quaternion)>(size, (byte)(1) != 0);
		}

		public void Add((Vector3, Quaternion) v)
		{
			((RingBuffer<(Vector3, Quaternion)>)(rb)).Add((v));
		}

		public unsafe void Draw(float unit, Color color)
		{
			switch (0)
			{
			default:
			{
				ProfilerMarker.AutoScope autoScope = ((ProfilerMarker*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref S_MovementDraw)))->Auto();
				try
				{
					switch (0)
					{
					default:
					{
						bool flag = (byte)(1) != 0;
						Vector3 vector = Vector3.zero;
						using IEnumerator<(Vector3, Quaternion)> enumerator = rb.GetEnumerator();
						Vector3 vector2 = default;
						Quaternion quaternion2 = default;
						while (true)
						{
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									UnityEngine.Debug.DrawLine((vector), (vector2), (color));
									goto IL_0098;
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 3;
									continue;
								default:
									(vector2, quaternion2) = enumerator.Current;
									if (!flag)
									{
										num = 1;
										continue;
									}
									goto IL_0098;
								case 2:
									break;
									IL_0098:
									num = 2;
									continue;
								}
								break;
							}
							ExtDebug.DrawTriangle((vector2), (unit), (quaternion2), (color), (1913848805));
							vector = vector2;
							flag = (byte)(0) != 0;
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)autoScope/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}
	}
}
