namespace Game.Core
{
	public static class NativeDialog
	{
		private class AndroidOkClickListener : AndroidJavaProxy
		{
			private readonly Action _onOk;

			public AndroidOkClickListener(Action onOk)
				: base("android.content.DialogInterface$OnClickListener")
			{
				_onOk = onOk;
			}

			public void onClick(AndroidJavaObject dialog, int which)
			{
				try
				{
					dialog.Call("dismiss");
				}
				catch
				{
				}
				_onOk?.Invoke();
			}
		}

		public static void ShowOk(string title, string content, Action onOk = null)
		{
			if (WrappersManagerImpl.IsPatched(57))
			{
				WrappersManagerImpl.GetPatch(57).__Gen_Wrap_33(title, content, onOk);
			}
			else
			{
				ShowAndroidOk(title, content, onOk);
			}
		}

		private static void ShowAndroidOk(string title, string content, Action onOk)
		{
			if (WrappersManagerImpl.IsPatched(58))
			{
				WrappersManagerImpl.GetPatch(58).__Gen_Wrap_33(title, content, onOk);
				return;
			}
			string title2 = title;
			string content2 = content;
			Action onOk2 = onOk;
			try
			{
				using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
				AndroidJavaObject activity = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				activity.Call("runOnUiThread", (AndroidJavaRunnable)(() =>
				{
					try
					{
						AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.app.AlertDialog$Builder", activity);
						androidJavaObject.Call<AndroidJavaObject>("setTitle", new object[1] { title2 });
						androidJavaObject.Call<AndroidJavaObject>("setMessage", new object[1] { content2 });
						androidJavaObject.Call<AndroidJavaObject>("setCancelable", new object[1] { false });
						androidJavaObject.Call<AndroidJavaObject>("setPositiveButton", new object[2]
						{
							"确定",
							new AndroidOkClickListener(onOk2)
						});
						androidJavaObject.Call<AndroidJavaObject>("create", Array.Empty<object>()).Call("show");
					}
					catch (Exception ex2)
					{
						UnityEngine.Debug.LogError("[NativeDialog] Android build dialog failed: " + ex2.Message);
						onOk2?.Invoke();
					}
				}));
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("[NativeDialog] Android show failed: " + ex.Message);
				onOk2?.Invoke();
			}
		}
	}
}
