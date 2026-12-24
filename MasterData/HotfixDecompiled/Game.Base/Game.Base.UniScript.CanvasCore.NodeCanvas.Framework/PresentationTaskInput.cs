namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	public abstract class PresentationTaskInput
	{
		internal sealed class Stored<T> : PresentationTaskInput where T : struct
		{
			[PoolManualRelease("命令执行或丢弃时归还")]
			private static readonly ObjectPool<Stored<T>> Pool = new ObjectPool<Stored<T>>(() => new Stored<T>(), null, null);

			internal T Value;

			internal static Stored<T> Rent(Scene scene, in T value)
			{
				if (TraceRt.On)
				{
					TraceRt.E0((0x2F8C5BDD ^ 980648279));
				}
				Stored<T> stored = Pool.Get();
				EntityRef<Scene> scene2 = (EntityRef<Scene>)(Scene)(scene);
				if (TraceRt.On)
				{
					TraceRt.WS((302679486));
				}
				stored.Scene = scene2;
				T value2 = value;
				if (TraceRt.On)
				{
					TraceRt.WS((322770165));
				}
				stored.Value = value2;
				return stored;
			}

			internal override void Release()
			{
				if (TraceRt.On)
				{
					TraceRt.E0((378986545));
				}
				if (TraceRt.On)
				{
					TraceRt.WO((null), (ExprUtility.Multiply((-925584561), (-547658485))));
				}
				Task = null;
				Scene = default;
				Value = default;
				Pool.Release(this);
			}
		}

		internal SimpleTask Task;

		internal EntityRef<Scene> Scene;

		public static PresentationTaskInput Store<T>(Scene scene, in T value) where T : struct
		{
			if (TraceRt.On)
			{
				TraceRt.E0((114188938));
			}
			return Stored<T>.Rent(scene, in value);
		}

		internal abstract void Release();
	}
}
