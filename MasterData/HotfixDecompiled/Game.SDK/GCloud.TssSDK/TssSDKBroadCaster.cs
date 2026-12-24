namespace GCloud.TssSDK
{
	public class TssSDKBroadCaster
	{
		public interface IListener
		{
			void OnRecvMsg(int type, string info);
		}

		private static volatile TssSDKBroadCaster mInstance = null;

		private static readonly object mLock = new object();

		private IListener mListener;

		private Thread mThread;

		private bool mIsRunning;

		public static TssSDKBroadCaster GetInstance()
		{
			if (mInstance == null)
			{
				lock (mLock)
				{
					if (mInstance == null)
					{
						mInstance = new TssSDKBroadCaster();
					}
				}
			}
			return mInstance;
		}

		private TssSDKBroadCaster()
		{
		}

		public void RegistListener(IListener listener)
		{
			if (listener == null || mIsRunning)
			{
				return;
			}
			lock (mLock)
			{
				if (!mIsRunning)
				{
					mIsRunning = true;
					mListener = listener;
					mThread = new Thread(DoRun);
					mThread.Start();
				}
			}
		}

		private void DoRun()
		{
			int num = 0;
			int num2 = -1;
			string text = null;
			if (OpenPipe() != 0)
			{
				return;
			}
			while (true)
			{
				num++;
				if (num % 1000 == 0)
				{
					num = 0;
					Thread.Sleep(3000);
				}
				string text2 = RecvMsg();
				if (text2 == null)
				{
					break;
				}
				int num3 = text2.IndexOf('|');
				if (num3 == -1 || text2.Length < 2)
				{
					break;
				}
				try
				{
					num2 = int.Parse(text2.Substring(0, num3));
					text = text2.Substring(num3 + 1);
				}
				catch (Exception)
				{
					num2 = -1;
					text = null;
				}
				if (num2 == -1 || text == null)
				{
					break;
				}
				BroadCastInfo(num2, text);
			}
			ClosePipe();
		}

		private void BroadCastInfo(int id, string info)
		{
			if (mListener != null && info != null)
			{
				mListener.OnRecvMsg(id, DecryptInfo(info));
			}
		}

		private int OpenPipe()
		{
			string s = TssSDK.Ioctl(18, "ilc_open_pipe");
			int num = -1;
			try
			{
				return int.Parse(s);
			}
			catch (Exception)
			{
				return -1;
			}
		}

		private void ClosePipe()
		{
			TssSDK.Ioctl(18, "ilc_close_pipe");
		}

		private string RecvMsg()
		{
			return TssSDK.Ioctl(18, "ilc_recv_pipe");
		}

		private string DecryptInfo(string info)
		{
			string cmd = $"dec_tss_info:{info}";
			return TssSDK.Ioctl(18, cmd);
		}
	}
}
