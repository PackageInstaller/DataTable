using System;
using System.Collections;

namespace IQIGame.Onigao.Framework;

public interface IEnumeratorTask
{
	IEnumerator DoIEnumeratorTask(Action finishCallback);
}
