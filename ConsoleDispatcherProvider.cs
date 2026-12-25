using Microsoft.Maui.Dispatching;

namespace Repro;

// Bindings need a dispatcher, which a platform provides in an app
sealed class ConsoleDispatcherProvider : IDispatcherProvider
{
	readonly ConsoleDispatcher dispatcher = new();

	public IDispatcher GetForCurrentThread() => dispatcher;

	sealed class ConsoleDispatcher : IDispatcher
	{
		public bool IsDispatchRequired => false;

		public bool Dispatch(Action action)
		{
			action();
			return true;
		}

		public bool DispatchDelayed(TimeSpan delay, Action action) => throw new NotSupportedException();

		public IDispatcherTimer CreateTimer() => throw new NotSupportedException();
	}
}
