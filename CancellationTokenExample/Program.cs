// See https://aka.ms/new-console-template for more information

var cancellationTokenSource = new CancellationTokenSource();
var task = ProcessRecordsAsync(cancellationTokenSource.Token);

cancellationTokenSource.CancelAfter(100);
await task;

return;

async Task ProcessRecordsAsync(CancellationToken token)
{
    for (var i = 0; i < 10000; i++)
    {
        token.ThrowIfCancellationRequested();

        await Task.Delay(10, token); // simulate work
        Console.WriteLine("Processed record {0}", i);
    }
}