//*****************************************************************************
//** 1292. Maximum Side Length of a Square with Sum Less than or Equal to    **
//** Threshold                                                      leetcode **
//*****************************************************************************
//** Prefix sums whisper where squares may grow,                             **
//** Each cell tests hope one length at a time,                              **
//** Memory runs flat so the cache can flow,                                 **
//** Speed wins when math and metal rhyme.                                   **
//*****************************************************************************

int maxSideLength(int** mat, int matSize, int* matColSize, int threshold)
{
    int m = matSize;
    int n = matColSize[0];
    int stride = n + 1;

    int64_t* prefix = (int64_t*)calloc((m + 1) * (n + 1), sizeof(int64_t));

    for (int r = 1; r <= m; r++)
    {
        int row = r * stride;
        int prev = (r - 1) * stride;

        for (int c = 1; c <= n; c++)
        {
            prefix[row + c] =
                mat[r - 1][c - 1] +
                prefix[prev + c] +
                prefix[row + c - 1] -
                prefix[prev + c - 1];
        }
    }

    int max_len = 0;

    for (int r = 1; r <= m; r++)
    {
        int row = r * stride;

        for (int c = 1; c <= n; c++)
        {
            int k = max_len + 1;

            if (r >= k && c >= k)
            {
                int64_t sum =
                    prefix[row + c] -
                    prefix[(r - k) * stride + c] -
                    prefix[row + c - k] +
                    prefix[(r - k) * stride + c - k];

                if (sum <= threshold)
                {
                    max_len = k;
                }
            }
        }
    }

    free(prefix);
    return max_len;
}