namespace AzurEngine.Streamix;

public interface IStreamixLogger
{
	bool IsDebugEnabled { get; }

	bool IsInfoEnabled { get; }

	bool IsWarningEnabled { get; }

	bool IsErrorEnabled { get; }

	void Debug(string message);

	void Info(string message);

	void Warn(string message);

	void Error(string message);

	void Debug<T1>(string format, T1 arg1);

	void Debug<T1, T2>(string format, T1 arg1, T2 arg2);

	void Debug<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3);

	void Debug<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4);

	void Info<T1>(string format, T1 arg1);

	void Info<T1, T2>(string format, T1 arg1, T2 arg2);

	void Info<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3);

	void Info<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4);

	void Warn<T1>(string format, T1 arg1);

	void Warn<T1, T2>(string format, T1 arg1, T2 arg2);

	void Warn<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3);

	void Warn<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4);

	void Error<T1>(string format, T1 arg1);

	void Error<T1, T2>(string format, T1 arg1, T2 arg2);

	void Error<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3);

	void Error<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4);
}
