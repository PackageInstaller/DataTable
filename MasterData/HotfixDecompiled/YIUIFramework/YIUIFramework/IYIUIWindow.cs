namespace YIUIFramework
{
	public interface IYIUIWindow
	{
		EWindowOption WindowOption { get; }

		bool ActiveSelf { get; }

		ETTask<bool> Open();

		ETTask<bool> Open<P1>(P1 p1);

		ETTask<bool> Open<P1, P2>(P1 p1, P2 p2);

		ETTask<bool> Open<P1, P2, P3>(P1 p1, P2 p2, P3 p3);

		ETTask<bool> Open<P1, P2, P3, P4>(P1 p1, P2 p2, P3 p3, P4 p4);

		ETTask<bool> Open<P1, P2, P3, P4, P5>(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5);

		void Close(bool tween = true, bool ignoreElse = false, EWindowCloseOption closeOption = EWindowCloseOption.None);
	}
}
