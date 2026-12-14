namespace Denxorz.Latch;

public class FullLatch
{
    private readonly object sync = new();
    private int latchDepth;

    public bool IsLatched
    {
        get
        {
            lock (sync)
            {
                return latchDepth > 0;
            }
        }
    }

    public void LatchAndRun(Action action)
    {
        lock (sync)
        {
            latchDepth++;
        }

        try
        {
            action();
        }
        finally
        {
            lock (sync)
            {
                latchDepth--;
            }
        }
    }

    public void RunIfNotLatched(Action action)
    {
        lock (sync)
        {
            if (latchDepth > 0)
            {
                return;
            }

            latchDepth++;
        }

        try
        {
            action();
        }
        finally
        {
            lock (sync)
            {
                latchDepth--;
            }
        }
    }
}
